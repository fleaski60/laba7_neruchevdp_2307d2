
namespace MonitoringApp.Observers
{
    public interface IObserver
    {
        void Update(string metricName, double value, string status);
    }
}