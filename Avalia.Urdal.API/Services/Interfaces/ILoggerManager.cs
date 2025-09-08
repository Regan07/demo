namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ILoggerManager
    {
        void LogInfo(string message);
        void LogWarn(string message);
        void LogDebug(string message);
        void LogError(string message);
        // Logs high-volume endpoint trace lines to a dedicated sink/file.
        void LogEndpointTrace(string message);
    }
}
