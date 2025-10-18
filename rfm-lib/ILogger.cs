using System;

namespace RfmLib
{
    /// <summary>
    /// Интерфейс для логирования
    /// </summary>
    public interface ILogger
    {
        void LogInfo(string message);
        void LogError(string message);
    }
}
