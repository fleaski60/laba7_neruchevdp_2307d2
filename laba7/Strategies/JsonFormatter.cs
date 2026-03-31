using System;
using System.Text.Json;

namespace MonitoringApp.Strategies
{
    public class JsonFormatter : IMessageFormatter
    {
        public string Format(string metricName, double value, string status)
        {
            var data = new { Timestamp = DateTime.Now, Metric = metricName, Value = value, Status = status };
            return JsonSerializer.Serialize(data);
        }
    }
}