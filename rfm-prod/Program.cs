using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Text;
using System.Text.Json;
using System.IO;
using RfmLib;


class Program
{

    static async Task Main()
    {
        try
        {
            var configService = new ConfigurationService();
            var appSettings = configService.GetAppSettings();

            var logger = new FileLogger(appSettings.Logging.LogFileName);

            logger.LogInfo("=== ЗАПУСК ПРИЛОЖЕНИЯ KFM ===");
            
            // Создаем экземпляр класса Fedsfm
            using var fedsfm = new APIFedsfm(appSettings, logger, false);
            
            // Выполняем авторизацию
            await fedsfm.AuthorizeAsync();

            // Выполняем основную логику работы с API
            var suspectCatalog = await fedsfm.GetTe21CatalogAsync();
            var suspectJson = suspectCatalog != null ? JsonSerializer.Serialize(suspectCatalog, new JsonSerializerOptions { WriteIndented = true }) : "Не получен";
            Console.WriteLine($"Suspect Catalog JSON:\n{suspectJson}");
            if (suspectCatalog != null && !string.IsNullOrEmpty(suspectCatalog.IdXml))
            {
                await fedsfm.DownloadTe21FileAsync(suspectCatalog);
            }
            
            var freezeCatalog = await fedsfm.GetMvkCatalogAsync();
            var freezeJson = freezeCatalog != null ? JsonSerializer.Serialize(freezeCatalog, new JsonSerializerOptions { WriteIndented = true }) : "Не получен";
            Console.WriteLine($"Freeze Catalog JSON:\n{freezeJson}");
            if (freezeCatalog != null && !string.IsNullOrEmpty(freezeCatalog.IdXml))
            {
                await fedsfm.DownloadMvkZipFileAsync(freezeCatalog);
            }

            var unCatalog = await fedsfm.GetUnCatalogAsync();
            var unJson = unCatalog != null ? JsonSerializer.Serialize(unCatalog, new JsonSerializerOptions { WriteIndented = true }) : "Не получен";
            Console.WriteLine($"Un Catalog JSON:\n{unJson}");
            if (unCatalog != null && !string.IsNullOrEmpty(unCatalog.IdXml))
            {
                await fedsfm.DownloadUnFileAsync(unCatalog);
            }

        }
        catch (AuthenticationException ex)
        {
            Console.WriteLine($"Ошибка авторизации: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Общая ошибка: {ex.Message}");
        }
    }



}