using System;

namespace MonitoringApp.Strategies
{
    public class HtmlFormatter : IMessageFormatter
    {
        public string Format(string metricName, double value, string status) =>
            $"<div class='alert'><b>{metricName}</b>: {value} <span class='status'>{status}</span></div>";
    }
}