using MonitoringApp.Strategies;

namespace MonitoringApp.Channels
{
    public abstract class NotificationChannel
    {
        protected IMessageFormatter _formatter;

        protected NotificationChannel(IMessageFormatter formatter)
        {
            _formatter = formatter;
        }

        //шаблонный метод
        public void SendNotification(string metricName, double value, string status)
        {
            string message = _formatter.Format(metricName, value, status);
            WriteToDestination(message);
        }

        protected abstract void WriteToDestination(string message);
    }
}