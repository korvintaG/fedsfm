using System;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace RfmLib
{
    /// <summary>
    /// Сервис для работы с конфигурацией приложения
    /// </summary>
    public class ConfigurationService
    {
        private readonly IConfiguration _configuration;

        public ConfigurationService()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            _configuration = builder.Build();
        }

        /// <summary>
        /// Получает настройки приложения
        /// </summary>
        /// <returns>Настройки приложения</returns>
        public AppSettings GetAppSettings()
        {
            var appSettings = new AppSettings();
            _configuration.Bind(appSettings);
            return appSettings;
        }

        /// <summary>
        /// Получает настройки API
        /// </summary>
        /// <returns>Настройки API</returns>
        public ApiSettings GetApiSettings()
        {
            return GetAppSettings().ApiSettings;
        }

        /// <summary>
        /// Получает учетные данные
        /// </summary>
        /// <returns>Учетные данные</returns>
        public Credentials GetCredentials()
        {
            return GetAppSettings().Credentials;
        }

        /// <summary>
        /// Получает настройки сертификата
        /// </summary>
        /// <returns>Настройки сертификата</returns>
        public Certificate GetCertificate()
        {
            return GetAppSettings().Certificate;
        }

        /// <summary>
        /// Получает настройки логирования
        /// </summary>
        /// <returns>Настройки логирования</returns>
        public Logging GetLogging()
        {
            return GetAppSettings().Logging;
        }
    }
}
