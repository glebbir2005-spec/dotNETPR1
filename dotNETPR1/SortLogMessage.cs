namespace dotNETPR1
{
    internal class SortLogMessage
    {
        public string Stage { get; }
        public string Message { get; }
        public int ProcessedElements { get; }
        public int TotalElements { get; }
        public int Comparisons { get; }
        public int Swaps { get; }
        public long ElapsedMilliseconds { get; }
        public string SourceThreadName { get; }
        public int SourceThreadId { get; }

        public SortLogMessage(
            string stage,
            string message,
            int processedElements,
            int totalElements,
            int comparisons,
            int swaps,
            long elapsedMilliseconds,
            string sourceThreadName,
            int sourceThreadId)
        {
            Stage = stage;
            Message = message;
            ProcessedElements = processedElements;
            TotalElements = totalElements;
            Comparisons = comparisons;
            Swaps = swaps;
            ElapsedMilliseconds = elapsedMilliseconds;
            SourceThreadName = sourceThreadName;
            SourceThreadId = sourceThreadId;
        }

        public string FormatMessage(string loggerThreadName, int loggerThreadId)
        {
            return $"{Message} | Обработано элементов: {ProcessedElements}/{TotalElements}, сравнений: {Comparisons}, перестановок: {Swaps}, время: {ElapsedMilliseconds} мс [Поток сортировки: {SourceThreadName} (ID {SourceThreadId}) -> Поток логирования: {loggerThreadName} (ID {loggerThreadId})]";
        }
    }
}