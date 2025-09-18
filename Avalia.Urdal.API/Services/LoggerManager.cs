using Avalia.Urdal.API.Services.Interfaces;
using NLog;

namespace Avalia.Urdal.API.Services
{
    public class LoggerManager : ILoggerManager
    {
        private static ILogger logger = LogManager.GetCurrentClassLogger();
        private static ILogger endpointTraceLogger = LogManager.GetLogger("EndpointTrace");

        public LoggerManager()
        {
        }

        public void LogDebug(string message)
        {
            logger.Debug(message);
        }

        public void LogError(string message)
        {
            logger.Error(message);
        }

        public void LogInfo(string message)
        {
            logger.Info(message);
        }

        public void LogWarn(string message)
        {
            logger.Warn(message);
        }

        public void LogEndpointTrace(string message)
        {
            // Keep layout minimal; Info level so rule can capture.
            endpointTraceLogger.Info(message);
        }
    }
}
