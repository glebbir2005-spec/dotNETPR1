using System;
using System.IO;

namespace dotNETPR1
{
    internal class LogDestinations
    {
        private readonly string filePath;

        public LogDestinations(string filePath)
        {
            this.filePath = filePath;
        }

        public void WriteToConsole(string message)
        {
            Console.WriteLine(message);
        }

        public void WriteToFile(string message)
        {
            File.AppendAllText(filePath, message + Environment.NewLine);
        }
    }
}