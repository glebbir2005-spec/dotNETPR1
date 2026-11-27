using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace dotNETPR1
{
    internal delegate int ItemComparer<in T>(T x, T y);
    internal class Box<T> : ICollection<T> where T : IBoxItem
    {
        private const int capacity = 100;
        private readonly T[] content = new T[capacity];
        private readonly object syncRoot = new object();
        private int count = 0;

        public int Count
        {
            get
            {
                lock (syncRoot)
                {
                    return count;
                }
            }
        }

        public bool IsReadOnly => false;

        public void Add(T item)
        {
            lock (syncRoot)
            {
                if (count < capacity)
                {
                    content[count] = item;
                    count++;
                }
            }
        }

        public void Clear()
        {
            lock (syncRoot)
            {
                Array.Clear(content, 0, count);
                count = 0;
            }
        }

        public bool Contains(T item)
        {
            lock (syncRoot)
            {
                return Array.IndexOf(content, item, 0, count) >= 0;
            }
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            lock (syncRoot)
            {
                Array.Copy(content, 0, array, arrayIndex, count);
            }
        }

        public bool Remove(T item)
        {
            lock (syncRoot)
            {
                int index = Array.IndexOf(content, item, 0, count);
                if (index < 0) return false;

                for (int i = index; i < count - 1; i++)
                {
                    content[i] = content[i + 1];
                }
                count--;
                content[count] = default;
                return true;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            T[] snapshot;
            lock (syncRoot)
            {
                snapshot = new T[count];
                Array.Copy(content, snapshot, count);
            }

            for (int i = 0; i < snapshot.Length; i++)
            {
                yield return snapshot[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public float CalculateTotalCost()
        {
            float totalCost = 0;
            foreach (T item in this)
            {
                totalCost += item.GetTotalCost();
            }
            return totalCost;
        }

        public int Compare(int firstIndex, int secondIndex, ItemComparer<T> comparer)
        {
            lock (syncRoot)
            {
                if (firstIndex < 0 || firstIndex >= count)
                    throw new ArgumentOutOfRangeException(nameof(firstIndex));
                if (secondIndex < 0 || secondIndex >= count)
                    throw new ArgumentOutOfRangeException(nameof(secondIndex));

                return comparer(content[firstIndex], content[secondIndex]);
            }
        }

        public void Sort(Func<T, T, int> compareFunc)
        {
            lock (syncRoot)
            {
                Array.Sort(content, 0, count, Comparer<T>.Create((x, y) => compareFunc(x, y)));
            }
        }

        public Task SortAsync(
            Func<T, T, int> compareFunc,
            Logger logger,
            int stepDelayMs = 200,
            CancellationToken cancellationToken = default)
        {
            if (compareFunc == null)
                throw new ArgumentNullException(nameof(compareFunc));
            if (stepDelayMs < 0)
                throw new ArgumentOutOfRangeException(nameof(stepDelayMs));

            BlockingCollection<SortLogMessage> logQueue = new BlockingCollection<SortLogMessage>();
            TaskCompletionSource<bool> sortTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            TaskCompletionSource<bool> loggerTcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

            Thread loggerThread = new Thread(() =>
            {
                try
                {
                    string loggerThreadName = Thread.CurrentThread.Name ?? "SortLoggerThread";
                    int loggerThreadId = Thread.CurrentThread.ManagedThreadId;

                    foreach (SortLogMessage entry in logQueue.GetConsumingEnumerable())
                    {
                        logger?.Log(entry.Stage, entry.FormatMessage(loggerThreadName, loggerThreadId));
                    }

                    loggerTcs.TrySetResult(true);
                }
                catch (Exception ex)
                {
                    loggerTcs.TrySetException(ex);
                }
            })
            {
                Name = "SortLoggerThread",
                IsBackground = true
            };

            Thread sortThread = new Thread(() =>
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                string sortThreadName = Thread.CurrentThread.Name ?? "SortThread";
                int sortThreadId = Thread.CurrentThread.ManagedThreadId;
                int processedElements = 0;
                int totalElements = 0;
                int comparisons = 0;
                int swaps = 0;

                try
                {
                    lock (syncRoot)
                    {
                        totalElements = count;

                        logQueue.Add(new SortLogMessage(
                            "Старт сортировки",
                            "Начало сортировки коллекции",
                            processedElements,
                            totalElements,
                            comparisons,
                            swaps,
                            stopwatch.ElapsedMilliseconds,
                            sortThreadName,
                            sortThreadId));

                        for (int i = 0; i < count; i++)
                        {
                            cancellationToken.ThrowIfCancellationRequested();

                            int targetIndex = i;
                            for (int j = i + 1; j < count; j++)
                            {
                                comparisons++;
                                if (compareFunc(content[j], content[targetIndex]) < 0)
                                {
                                    targetIndex = j;
                                }
                            }

                            if (targetIndex != i)
                            {
                                T temp = content[i];
                                content[i] = content[targetIndex];
                                content[targetIndex] = temp;
                                swaps++;
                            }

                            processedElements = i + 1;

                            if (stepDelayMs > 0)
                            {
                                if (cancellationToken.CanBeCanceled)
                                {
                                    if (cancellationToken.WaitHandle.WaitOne(stepDelayMs))
                                    {
                                        cancellationToken.ThrowIfCancellationRequested();
                                    }
                                }
                                else
                                {
                                    Thread.Sleep(stepDelayMs);
                                }
                            }

                            logQueue.Add(new SortLogMessage(
                                "Выполнение сортировки",
                                $"Обработка элемента #{processedElements}",
                                processedElements,
                                totalElements,
                                comparisons,
                                swaps,
                                stopwatch.ElapsedMilliseconds,
                                sortThreadName,
                                sortThreadId));
                        }

                        stopwatch.Stop();

                        logQueue.Add(new SortLogMessage(
                            "Завершение сортировки",
                            "Сортировка коллекции завершена",
                            processedElements,
                            totalElements,
                            comparisons,
                            swaps,
                            stopwatch.ElapsedMilliseconds,
                            sortThreadName,
                            sortThreadId));
                    }

                    sortTcs.TrySetResult(true);
                }
                catch (OperationCanceledException)
                {
                    stopwatch.Stop();
                    logQueue.Add(new SortLogMessage(
                        "Отмена сортировки",
                        "Сортировка коллекции отменена",
                        processedElements,
                        totalElements,
                        comparisons,
                        swaps,
                        stopwatch.ElapsedMilliseconds,
                        sortThreadName,
                        sortThreadId));
                    sortTcs.TrySetCanceled(cancellationToken);
                }
                catch (Exception ex)
                {
                    stopwatch.Stop();
                    logQueue.Add(new SortLogMessage(
                        "Ошибка сортировки",
                        $"Ошибка во время сортировки: {ex.Message}",
                        processedElements,
                        totalElements,
                        comparisons,
                        swaps,
                        stopwatch.ElapsedMilliseconds,
                        sortThreadName,
                        sortThreadId));
                    sortTcs.TrySetException(ex);
                }
                finally
                {
                    logQueue.CompleteAdding();
                }
            })
            {
                Name = "SortThread",
                IsBackground = true
            };

            try
            {
                loggerThread.Start();
                sortThread.Start();
            }
            catch
            {
                logQueue.CompleteAdding();
                if (loggerThread.IsAlive)
                {
                    loggerThread.Join();
                }
                logQueue.Dispose();
                throw;
            }

            return WaitAndDisposeAsync(sortTcs.Task, loggerTcs.Task, logQueue);
        }

        private static async Task WaitAndDisposeAsync(Task sortTask, Task loggerTask, BlockingCollection<SortLogMessage> logQueue)
        {
            try
            {
                await Task.WhenAll(sortTask, loggerTask).ConfigureAwait(false);
            }
            finally
            {
                logQueue.Dispose();
            }
        }

        public void ForEach(Action<T> action)
        {
            T[] snapshot;
            lock (syncRoot)
            {
                snapshot = new T[count];
                Array.Copy(content, snapshot, count);
            }

            for (int i = 0; i < snapshot.Length; i++)
            {
                action(snapshot[i]);
            }
        }
    }
}