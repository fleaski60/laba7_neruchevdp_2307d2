using System;
using System.IO;
using MonitoringApp.Strategies;

namespace MonitoringApp.Channels
{
    public class FileChannel : NotificationChannel
    {
        private readonly string _filePath;
        public FileChannel(IMessageFormatter formatter, string filePath) : base(formatter)
        {
            _filePath = filePath;
        }

        protected override void WriteToDestination(string message)
        {
            File.AppendAllText(_filePath, message + Environment.NewLine);
            Console.WriteLine($"[FILE LOG]: Сообщение записано в {_filePath}");
        }
    }
}