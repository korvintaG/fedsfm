using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RfmLib
{
    /// <summary>
    /// Сервис для логирования HTTP-запросов и ответов в JSON формате
    /// </summary>
    public class HttpLogger
    {
        private readonly ILogger _logger;

        public HttpLogger(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Логирует HTTP-запрос в JSON формате
        /// </summary>
        public async Task LogRequestAsync(string prefix, HttpRequestMessage request, string suffix, string? requestBody = null)
        {
            try
            {
                var requestLog = new
                {
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                    type = "HTTP_REQUEST",
                    method = request.Method.Method,
                    url = request.RequestUri?.ToString(),
                    headers = GetHeaders(request.Headers),
                    content = new
                    {
                        type = request.Content?.Headers.ContentType?.ToString(),
                        length = request.Content?.Headers.ContentLength,
                        body = requestBody ?? await GetRequestBodyAsync(request)
                    }
                };

                var json = JsonSerializer.Serialize(requestLog, new JsonSerializerOptions 
                { 
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                _logger.LogInfo($"=== REQUEST URI ===\n{requestLog.url}");
                _logger.LogInfo($"=== HTTP REQUEST ===\n{json}");

                // Сохраняем JSON в файл
                if (prefix != "" && suffix != "")
                  await SaveJsonToFileAsync(json, prefix + "Req" + suffix);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка логирования запроса: {ex.Message}");
            }
        }

        /// <summary>
        /// Логирует HTTP-ответ в JSON формате
        /// </summary>
        public async Task LogResponseAsync(string prefix, HttpResponseMessage response, string suffix, string? responseBody = null)
        {
            try
            {
                var responseLog = new
                {
                    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                    type = "HTTP_RESPONSE",
                    statusCode = (int)response.StatusCode,
                    reasonPhrase = response.ReasonPhrase,
                    headers = GetHeaders(response.Headers),
                    content = new
                    {
                        type = response.Content.Headers.ContentType?.ToString(),
                        length = response.Content.Headers.ContentLength,
                        body = responseBody ?? await GetResponseBodyAsync(response)
                    }
                };

                var json = JsonSerializer.Serialize(responseLog, new JsonSerializerOptions 
                { 
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                _logger.LogInfo($"=== HTTP RESPONSE ===\n{json}");
                
                // Сохраняем JSON в файл
                await SaveJsonToFileAsync(json, prefix + "Resp" + suffix);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка логирования ответа: {ex.Message}");
            }
        }

        /// <summary>
        /// Получает тело запроса
        /// </summary>
        private async Task<string?> GetRequestBodyAsync(HttpRequestMessage request)
        {
            if (request.Content == null) return null;

            try
            {
                var content = await request.Content.ReadAsStringAsync();
                return content.Length > 1000 ? content.Substring(0, 1000) + "..." : content;
            }
            catch
            {
                return "[Не удалось прочитать тело запроса]";
            }
        }

        /// <summary>
        /// Получает тело ответа
        /// </summary>
        private async Task<string?> GetResponseBodyAsync(HttpResponseMessage response)
        {
            try
            {
                var content = await response.Content.ReadAsStringAsync();
                return content.Length > 1000 ? content.Substring(0, 1000) + "..." : content;
            }
            catch
            {
                return "[Не удалось прочитать тело ответа]";
            }
        }

        /// <summary>
        /// Получает заголовки HTTP
        /// </summary>
        private object GetHeaders(IEnumerable<KeyValuePair<string, IEnumerable<string>>> headers)
        {
            var headerDict = new Dictionary<string, string[]>();
            
            foreach (var header in headers)
            {
                headerDict[header.Key] = header.Value.ToArray();
            }

            return headerDict;
        }

        /// <summary>
        /// Сохраняет JSON в файл с временной меткой
        /// </summary>
        private async Task SaveJsonToFileAsync(string json, string type)
        {
            try
            {
                var fileName = $"{type}.json";
                
                await File.WriteAllTextAsync(fileName, json, Encoding.UTF8);
                
                _logger.LogInfo($"JSON сохранен в файл: {fileName}");
                _logger.LogInfo($"Полный путь: {Path.GetFullPath(fileName)}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка сохранения JSON в файл: {ex.Message}");
            }
        }
    }
}
