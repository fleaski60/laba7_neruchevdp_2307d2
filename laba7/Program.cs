using System;
using MonitoringApp.Core;
using MonitoringApp.Observers;
using MonitoringApp.Channels;
using MonitoringApp.Strategies;

namespace MonitoringApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var monitor = new MonitoringSystem();

            var observer1 = new NotificationObserver(new ConsoleChannel(new TextFormatter()));

            var observer2 = new NotificationObserver(new ConsoleChannel(new JsonFormatter()));

            var observer3 = new NotificationObserver(new FileChannel(new HtmlFormatter(), "log.html"));

            monitor.Attach(observer1);
            monitor.Attach(observer2);
            monitor.Attach(observer3);

            Console.WriteLine("Система мониторинга запущена...");
            Console.WriteLine("Нажмите Ctrl+C для выхода.");

            for (int i = 0; i < 10; i++)
            {
                monitor.RunSimulation();
                Thread.Sleep(1500);
            }
        }
    }
}