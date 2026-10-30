using System;

namespace dotNETPR1
{
    internal class Logger
    {
        public event Action<string> LogEvent;

        public void Log<T>(string stage, T data)
        {
            string message = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {stage}: {data?.ToString()}";
            LogEvent?.Invoke(message);
        }
    }
}