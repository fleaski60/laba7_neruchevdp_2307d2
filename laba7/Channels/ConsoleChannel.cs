using System;
using System.IO;
using MonitoringApp.Strategies;

namespace MonitoringApp.Channels
{
    public class ConsoleChannel : NotificationChannel
    {
        public ConsoleChannel(IMessageFormatter formatter) : base(formatter) { }

        protected override void WriteToDestination(string message)
        {
            Console.WriteLine($"[CONSOLE OUT]: {message}");
        }
    }
}