using System;
using System.IO;

namespace dotNETPR1
{
    internal class LogDestinations
    {
        private readonly string filePath;
        private readonly object syncLock = new object();

        public LogDestinations(string filePath)
        {
            this.filePath = filePath;
        }

        public void WriteToConsole(string message)
        {
            lock (syncLock)
            {
                Console.WriteLine(message);
            }
        }

        public void WriteToFile(string message)
        {
            lock (syncLock)
            {
                File.AppendAllText(filePath, message + Environment.NewLine);
            }
        }
    }
}