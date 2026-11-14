using System;
using System.Collections;
using System.Collections.Generic;

namespace dotNETPR1
{
    internal delegate int ItemComparer<in T>(T x, T y);
    internal class Box<T> : ICollection<T> where T : IBoxItem
    {
        private const int capacity = 100;
        private readonly T[] content = new T[capacity];
        private int count = 0;

        public int Count => count;
        public bool IsReadOnly => false;

        public void Add(T item)
        {
            if (count < capacity)
            {
                content[count] = item;
                count++;
            }
        }

        public void Clear() => count = 0;

        public bool Contains(T item) => Array.IndexOf(content, item, 0, count) >= 0;

        public void CopyTo(T[] array, int arrayIndex) => Array.Copy(content, 0, array, arrayIndex, count);

        public bool Remove(T item)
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

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < count; i++)
            {
                yield return content[i];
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
            if (firstIndex < 0 || firstIndex >= count)
                throw new ArgumentOutOfRangeException(nameof(firstIndex));
            if (secondIndex < 0 || secondIndex >= count)
                throw new ArgumentOutOfRangeException(nameof(secondIndex));

            return comparer(content[firstIndex], content[secondIndex]);
        }

        public void Sort(Func<T, T, int> compareFunc)
        {
            Array.Sort(content, 0, count, Comparer<T>.Create((x, y) => compareFunc(x, y)));
        }

        public void ForEach(Action<T> action)
        {
            for (int i = 0; i < count; i++)
            {
                action(content[i]);
            }
        }


    }
}