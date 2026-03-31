using MonitoringApp.Channels;

namespace MonitoringApp.Observers
{
    public class NotificationObserver : IObserver
    {
        private readonly NotificationChannel _channel;

        public NotificationObserver(NotificationChannel channel)
        {
            _channel = channel;
        }

        public void Update(string metricName, double value, string status)
        {
            _channel.SendNotification(metricName, value, status);
        }
    }
}