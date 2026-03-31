using System;
using System.Collections.Generic;
using MonitoringApp.Observers;

namespace MonitoringApp.Core
{
    public class MonitoringSystem
    {
        private readonly List<IObserver> _observers = new List<IObserver>();
        private readonly Random _random = new Random();

        public void Attach(IObserver observer) => _observers.Add(observer);
        public void Detach(IObserver observer) => _observers.Remove(observer);

        public void Notify(string metricName, double value, string status)
        {
            foreach (var observer in _observers)
            {
                observer.Update(metricName, value, status);
            }
        }

        public void RunSimulation()
        {
            double cpu = _random.NextDouble() * 100;
            double ram = _random.NextDouble() * 100;

            Console.WriteLine($"\n--- Мониторинг --- CPU: {cpu:F1}%, RAM: {ram:F1}%");

            if (cpu > 80)
                Notify("CPU_LOAD", cpu, "CRITICAL");

            if (ram > 90)
                Notify("MEMORY_USAGE", ram, "WARNING");
        }
    }
}