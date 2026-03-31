
namespace MonitoringApp.Strategies
{
    public interface IMessageFormatter
    {
        string Format(string metricName, double value, string status);
    }
}