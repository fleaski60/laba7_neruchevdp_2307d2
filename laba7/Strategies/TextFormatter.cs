using System;

namespace MonitoringApp.Strategies
{
    public class TextFormatter : IMessageFormatter
    {
        public string Format(string metricName, double value, string status) =>
            $"[LOG] {DateTime.Now}: {metricName} = {value} ({status})";
    }
}