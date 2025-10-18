using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text;
using System.IO;

namespace RfmLib
{
    /// <summary>
    /// Класс для работы с API ФСФМ (Федеральная служба по финансовому мониторингу)
    /// </summary>
    public class APIFedsfm : IDisposable
    {
        private readonly AppSettings _appSettings;
        private readonly ILogger _logger;
        private readonly HttpLogger _httpLogger;
        private readonly AuthenticationService _authService;
        private readonly bool _isTest;
        private HttpClient? _client;

        /// <summary>
        /// Конструктор класса APIFedsfm
        /// </summary>
        public APIFedsfm(AppSettings appSettings, ILogger logger, bool isTest = true)
        {
            _isTest = isTest;

            // Загружаем конфигурацию
            _appSettings = appSettings ?? throw new ArgumentNullException(nameof(appSettings));
            
            // Создаем логгеры
            _logger = logger;
            _httpLogger = new HttpLogger(_logger);

            // Создаем сервис авторизации
            string authenticateUrl = isTest ? _appSettings.ApiSettings.TestAuthenticateUrl : _appSettings.ApiSettings.ProdAuthenticateUrl;
            _authService = new AuthenticationService(
                authenticateUrl,
                _logger
            );
        }   

        /// <summary>
        /// Выполняет авторизацию и означивает авторизованный HttpClient
        /// </summary>
        public async Task AuthorizeAsync()
        {
            _logger.LogInfo("=== ВЫПОЛНЕНИЕ АВТОРИЗАЦИИ ===");
            _logger.LogInfo($"API Base URL: {_appSettings.ApiSettings.BaseUrl}");
            _logger.LogInfo($"User Name: {_appSettings.Credentials.UserName}");
            _logger.LogInfo($"Certificate Serial: {_appSettings.Certificate.SerialNumber}");

            _client = await _authService.GetAuthorizedClientAsync(
                _appSettings.Credentials.UserName,
                _appSettings.Credentials.Password,
                _appSettings.Certificate.SerialNumber
            );

            _logger.LogInfo("✅ Авторизация выполнена успешно");
        }

        /// <summary>
        /// Получение информации об актуальном Перечне организаций и физических лиц, в отношении которых имеются сведения об их причастности к экстремистской деятельности или терроризму в тестовом режиме
        /// </summary>
        /// <returns>Ответ каталога</returns>
        public async Task<CatalogResponse?> GetTe2CatalogAsync()
        {
            _logger.LogInfo("=== ЗАПРОС Получение информации об актуальном Перечне организаций и физических лиц, в отношении которых имеются сведения об их причастности к экстремистской деятельности или терроризму в тестовом режиме ===");

                if (_isTest)
                    return await GetCatalogAsync(
                        _appSettings.ApiSettings.TestTe2CatalogUrl,
                        "1_",
                        "TE"
                    );
                else
                    return await GetCatalogAsync(
                        _appSettings.ApiSettings.ProdTe2CatalogUrl);
        }


        /// <summary>
        /// Получение информации об актуальном Перечне организаций и физических лиц, в отношении которых имеются сведения об их причастности к экстремистской деятельности или терроризму.
        /// </summary>
        /// <returns>Ответ каталога</returns>
        public async Task<CatalogResponse?> GetTe21CatalogAsync()
        {
            _logger.LogInfo("=== ЗАПРОС Получение информации об актуальном Перечне организаций и физических лиц, в отношении которых имеются сведения об их причастности к экстремистской деятельности или терроризму. ===");

                return await GetCatalogAsync(
                    _appSettings.ApiSettings.ProdTe21CatalogUrl
                );
        }


        /// <summary>
        /// Получение информации об актуальном списке лиц, в отношении которых действует решение Комиссии о замораживании (блокировании) принадлежащих им денежных средств или иного имущества.
        /// </summary>
        /// <returns>Ответ каталога</returns>
        public async Task<CatalogResponse?> GetMvkCatalogAsync()
        {
            _logger.LogInfo("=== ЗАПРОС Получение информации об актуальном списке лиц, в отношении которых действует решение Комиссии о замораживании (блокировании) принадлежащих им денежных средств или иного имущества. ===");
            
            if (_isTest)
              return await GetCatalogAsync(
                  _appSettings.ApiSettings.TestMvkCatalogUrl,
                  "3_",
                  "MVK"
              );
            else
              return await GetCatalogAsync(
                  _appSettings.ApiSettings.ProdMvkCatalogUrl
              );

        }

        /// <summary>
        /// Получение информации об актуальной версии сводного перечня организаций и физических лиц, включенных в перечни организаций и физических лиц, связанных с терроризмом или с распространением оружия массового уничтожения, составляемые в соответствии с решениями Совета Безопасности ООН (англоязычная версия перечня).
        /// </summary>
        /// <returns>Ответ каталога</returns>
        public async Task<CatalogResponse?> GetUnCatalogAsync()
        {
            _logger.LogInfo("=== ЗАПРОС Получение информации об актуальной версии сводного перечня организаций и физических лиц, включенных в перечни организаций и физических лиц, связанных с терроризмом или с распространением оружия массового уничтожения, составляемые в соответствии с решениями Совета Безопасности ООН (англоязычная версия перечня). ===");
            
              return await GetCatalogAsync(
                  _appSettings.ApiSettings.ProdUnCatalogUrl
              );

        }


        /// <summary>
        /// Общая функция для обработки каталогов
        /// </summary>
        /// <param name="url">URL endpoint</param>
        /// <param name="respPrefix">Префикс файла лога</param>
        /// <param name="respSuffix">Суффикс файла лога</param>
        /// <returns>Ответ каталога</returns>
        private async Task<CatalogResponse?> GetCatalogAsync(string url, string respPrefix="", string respSuffix="")
        {
            if (_client == null)
            {
                _logger.LogError("❌ HttpClient не инициализирован. Сначала выполните авторизацию.");
                return null;
            }

            try
            {
                // Создаем HTTP-запрос
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                
                // Логируем запрос
                await _httpLogger.LogRequestAsync("", request, "");
                
                var response = await _client.SendAsync(request);
                string responseContent = await response.Content.ReadAsStringAsync();
                
                // Логируем ответ
                await _httpLogger.LogResponseAsync(respPrefix, response, respSuffix, responseContent);

                // Парсим JSON ответ каталога
                var catalogResponse = JsonSerializer.Deserialize<CatalogResponse>(responseContent);
                
                if (catalogResponse != null && !string.IsNullOrEmpty(catalogResponse.IdXml))
                {
                    return catalogResponse;
                }
                else
                {
                    _logger.LogError("❌ ID файла не найден в ответе каталога");
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при обработке каталогов: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Универсальная функция скачивания файла по ID
        /// </summary>
        /// <param name="catalogResponse">Ответ каталога с ID XML</param>
        /// <param name="url">URL endpoint для скачивания</param>
        /// <param name="ext">Расширение скачиваемого файла (например, zip, xml)</param>
        /// <param name="prefix">Префикс имени скачиваемого файла</param>
        /// <param name="logReqPrefix">Префикс лога запроса</param>
        /// <param name="logReqSuffix">Суффикс лога запроса</param>
        /// <returns>Task</returns>
        private async Task DownloadFileByIdAsync(
            CatalogResponse catalogResponse,
            string url,
            string ext,
            string prefix,
            string logReqPrefix="",
            string logReqSuffix="")
        {
            if (_client == null)
            {
                _logger.LogError("❌ HttpClient не инициализирован.");
                return;
            }

            if (catalogResponse == null || string.IsNullOrEmpty(catalogResponse.IdXml))
            {
                _logger.LogError("❌ CatalogResponse или IdXml не задан.");
                return;
            }

            try
            {
                // Создаем данные в формате application/x-www-form-urlencoded
                var formData = $"id={catalogResponse.IdXml}";
                var httpContent = new StringContent(formData, Encoding.UTF8, "application/x-www-form-urlencoded");
                
                _logger.LogInfo("=== ЗАПРОС ПОЛУЧЕНИЯ ФАЙЛА ===");
                
                // Создаем HTTP-запрос
                var request = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = httpContent
                };
                
                // Логируем запрос
                await _httpLogger.LogRequestAsync(logReqPrefix, request, logReqSuffix, formData);
                
                var response = await _client.SendAsync(request);
                
                if (response.IsSuccessStatusCode)
                {
                    // Получаем бинарные данные файла
                    byte[] fileData = await response.Content.ReadAsByteArrayAsync();
                    _logger.LogInfo($"Размер файла: {fileData.Length} байт");
                    
                    // Создаем имя файла с текущей датой и временем
                    string fileName = $"{prefix}_{catalogResponse.Date.ToString("yyyyMMdd")}.{ext}";
                    
                    // Сохраняем файл на диск
                    await File.WriteAllBytesAsync(fileName, fileData);
                    
                    _logger.LogInfo($"✅ Файл успешно сохранен: {fileName}");
                    _logger.LogInfo($"Полный путь: {Path.GetFullPath(fileName)}");
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"❌ Ошибка получения файла: {response.StatusCode}");
                    _logger.LogError($"Ошибка: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при скачивании файла: {ex.Message}");
            }
        }

        /// <summary>
        /// Получение zip-файла Перечня организаций и физических лиц, в отношении которых имеются сведения об их причастности к экстремистской деятельности или терроризму.
        /// </summary>
        /// <param name="catalogResponse">Ответ каталога с ID XML</param>
        /// <returns>Task</returns>
        public async Task DownloadTe2FileAsync(CatalogResponse catalogResponse)
        {
                if (_isTest)
                    await DownloadFileByIdAsync(
                        catalogResponse,
                        _appSettings.ApiSettings.TestTe2FileUrl,
                        "zip",
                        "suspect",
                        "2_",
                        "TE"
                    );
                else
                    await DownloadFileByIdAsync(
                        catalogResponse,
                        _appSettings.ApiSettings.ProdTe2FileUrl,
                        "zip",
                        "suspect"
                    );
        }

        /// <summary>
        /// Получение zip-файла Перечня организаций и физических лиц, в отношении которых имеются сведения об их причастности к экстремистской деятельности или терроризму.
        /// </summary>
        /// <param name="catalogResponse">Ответ каталога с ID XML</param>
        /// <returns>Task</returns>
        public async Task DownloadTe21FileAsync(CatalogResponse catalogResponse)
        {
                await DownloadFileByIdAsync(
                    catalogResponse,
                    _appSettings.ApiSettings.ProdTe21FileUrl,
                    "zip",
                    "suspect"
                );
        }

        /// <summary>
        /// Получение xml-файла актуальной версии сводного перечня организаций и физических лиц, включенных в перечни организаций и физических лиц, связанных с терроризмом или с распространением оружия массового уничтожения, составляемые в соответствии с решениями Совета Безопасности ООН (англоязычная версия перечня).
        /// </summary>
        /// <param name="catalogResponse">Ответ каталога </param>
        /// <returns>Task</returns>
        public async Task DownloadUnFileAsync(CatalogResponse catalogResponse)
        {
                await DownloadFileByIdAsync(
                    catalogResponse,
                    _appSettings.ApiSettings.ProdUnFileUrl,
                    "xml",
                    "un"
                );
        }

        /// <summary>
        /// Получение zip-файла списка лиц, в отношении которых действует решение Комиссии о замораживании (блокировании) принадлежащих им денежных средств или иного имущества.
        /// </summary>
        /// <param name="catalogResponse">Ответ каталога с ID XML</param>
        /// <returns>Task</returns>
        public async Task DownloadMvkZipFileAsync(CatalogResponse catalogResponse)
        {
            if (_isTest)
                await DownloadFileByIdAsync(
                    catalogResponse,
                    _appSettings.ApiSettings.TestMvkZipFileUrl,
                    "zip",
                    "freeze",
                    "4_",
                    "MVK"
                );
            else
                await DownloadFileByIdAsync(
                    catalogResponse,
                    _appSettings.ApiSettings.ProdMvkZipFileUrl,
                    "zip",
                    "freeze"
                );
        }

        /// <summary>
        /// Получение XML - файла списка лиц, в отношении которых действует решение Комиссии о замораживании (блокировании) принадлежащих им денежных средств или иного имущества.
        /// </summary>
        /// <param name="catalogResponse">Ответ каталога с ID XML</param>
        /// <returns>Task</returns>
        public async Task DownloadMvkFileAsync(CatalogResponse catalogResponse)
        {
            if (_isTest)
            await DownloadFileByIdAsync(
                catalogResponse,
                    _appSettings.ApiSettings.TestMvkFileUrl,
                    "xml",
                    "freeze",
                    "5_",
                    "MVKXML"
                );
            else
                await DownloadFileByIdAsync(
                    catalogResponse,
                    _appSettings.ApiSettings.ProdMvkFileUrl,
                    "xml",
                    "freeze"
                );
        }

        /// <summary>
        /// Освобождает ресурсы
        /// </summary>
        public void Dispose()
        {
            _client?.Dispose();
        }
    }
}
