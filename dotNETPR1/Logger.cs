using System;

namespace dotNETPR1
{
    internal class Logger
    {
        private readonly object logLock = new object();

        public event Action<string> LogEvent;

        public void Log<T>(string stage, T data)
        {
            lock (logLock)
            {
                string message = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {stage}: {data?.ToString()}";
                LogEvent?.Invoke(message);
            }
        }
    }
}