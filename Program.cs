using System;

namespace Adapter
{
    public interface ILogger
    {
        void Log(string message);
    }

    public class ModernAnalytics
    {
        public void TrackEvent(string eventName, int severity)
        {
            Console.WriteLine($"[ModernAnalytics] Event='{eventName}', Severity={severity}");
        }
    }

    public class AnalyticsLoggerAdapter : ILogger
    {
        private readonly ModernAnalytics _analytics;

        public AnalyticsLoggerAdapter(ModernAnalytics analytics)
        {
            _analytics = analytics;
        }

        public void Log(string message)
        {

            var severity = InferSeverity(message);

            _analytics.TrackEvent(message, severity);
        }

        private static int InferSeverity(string message)
        {
            var upper = message.ToUpperInvariant();

            if (upper.Contains("FATAL") || upper.Contains("ERROR") || upper.Contains("EXCEPTION"))
                return 3;

            if (upper.Contains("WARN") || upper.Contains("WARNING"))
                return 2;

            return 1;
        }
    }

    public class OrderService
    {
        private readonly ILogger _logger;

        public OrderService(ILogger logger)
        {
            _logger = logger;
        }

        public void CreateOrder(int orderId)
        {
            _logger.Log($"INFO: Creating order #{orderId}");
            _logger.Log($"WARN: Order #{orderId} missing optional address field");
            _logger.Log($"ERROR: Payment failed for order #{orderId}");
        }
    }

    internal class Program
    {
        static void Main()
        {
            var analytics = new ModernAnalytics();
            ILogger logger = new AnalyticsLoggerAdapter(analytics);

            var service = new OrderService(logger);
            service.CreateOrder(123);

            Console.WriteLine("Done.");
        }
    }
}
