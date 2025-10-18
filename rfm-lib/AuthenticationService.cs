using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RfmLib
{
    /// <summary>
    /// Сервис для авторизации в API ФСФМ
    /// </summary>
    public class AuthenticationService
    {
        private readonly string _apiUrl;
        private readonly ILogger _logger;

        public AuthenticationService(string apiUrl, ILogger logger)
        {
            _apiUrl = apiUrl ?? throw new ArgumentNullException(nameof(apiUrl));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Получает авторизованный HttpClient с сертификатом и Bearer токеном
        /// </summary>
        /// <param name="userName">Имя пользователя для авторизации</param>
        /// <param name="password">Пароль для авторизации</param>
        /// <param name="certificateSerialNumber">Серийный номер сертификата</param>
        /// <returns>HttpClient с настроенным сертификатом и Bearer токеном</returns>
        /// <exception cref="AuthenticationException">Выбрасывается при ошибке авторизации</exception>
        public async Task<HttpClient> GetAuthorizedClientAsync(string userName, string password, string certificateSerialNumber)
        {
            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("Имя пользователя не может быть пустым", nameof(userName));
            
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Пароль не может быть пустым", nameof(password));
            
            if (string.IsNullOrWhiteSpace(certificateSerialNumber))
                throw new ArgumentException("Серийный номер сертификата не может быть пустым", nameof(certificateSerialNumber));

            try
            {
                // Загружаем сертификат
                var certificate = LoadCertificate(certificateSerialNumber);
                
                // Создаем HttpClient с сертификатом
                var handler = new HttpClientHandler();
                handler.ClientCertificates.Add(certificate);
                var client = new HttpClient(handler);

                // Выполняем авторизацию
                var accessToken = await AuthenticateAsync(client, userName, password);
                
                // Устанавливаем Bearer токен
                client.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", accessToken);

                _logger.LogInfo("Успешно получен авторизованный HttpClient");
                return client;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при создании авторизованного HttpClient: {ex.Message}");
                throw new AuthenticationException("Не удалось создать авторизованное соединение", ex);
            }
        }

        /// <summary>
        /// Загружает сертификат по серийному номеру
        /// </summary>
        private X509Certificate2 LoadCertificate(string serialNumber)
        {
            _logger.LogInfo($"Загрузка сертификата с серийным номером: {serialNumber}");
            
            using var store = new X509Store("My", StoreLocation.CurrentUser);
            store.Open(OpenFlags.OpenExistingOnly | OpenFlags.ReadOnly);
            
            var found = store.Certificates.Find(X509FindType.FindBySerialNumber, serialNumber, false);
            
            if (found.Count == 0)
            {
                throw new AuthenticationException($"Сертификат с серийным номером {serialNumber} не найден");
            }

            _logger.LogInfo("Сертификат успешно загружен");
            return found[0];
        }

        /// <summary>
        /// Выполняет авторизацию и получает access token
        /// </summary>
        private async Task<string> AuthenticateAsync(HttpClient client, string userName, string password)
        {
            _logger.LogInfo("Начало процесса авторизации");
            
            // Создаем данные для авторизации
            var loginData = new
            {
                userName = userName,
                password = password
            };

            // Сериализуем в JSON
            string jsonContent = JsonSerializer.Serialize(loginData);
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            _logger.LogInfo($"Отправка запроса авторизации на {_apiUrl}");
            _logger.LogInfo($"JSON: {jsonContent}");

            // Отправляем запрос
            var response = await client.PostAsync(_apiUrl, httpContent);
            string responseContent = await response.Content.ReadAsStringAsync();

            _logger.LogInfo($"HTTP Status: {response.StatusCode}");
            _logger.LogInfo($"Response Body: {responseContent}");

            if (!response.IsSuccessStatusCode)
            {
                throw new AuthenticationException($"Ошибка авторизации. HTTP Status: {response.StatusCode}, Response: {responseContent}");
            }

            // Парсим ответ
            var apiResponse = JsonSerializer.Deserialize<ApiResponse>(responseContent);
            
            if (apiResponse == null)
            {
                throw new AuthenticationException("Не удалось десериализовать ответ авторизации");
            }

            if (!apiResponse.Success)
            {
                var errorMessage = apiResponse.Error ?? "Неизвестная ошибка авторизации";
                if (apiResponse.HasErrors && apiResponse.Errors != null)
                {
                    errorMessage += $". Дополнительные ошибки: {string.Join(", ", apiResponse.Errors)}";
                }
                throw new AuthenticationException($"Авторизация не удалась: {errorMessage}");
            }

            if (string.IsNullOrEmpty(apiResponse.Value?.AccessToken))
            {
                throw new AuthenticationException("Access Token не найден в ответе авторизации");
            }

            _logger.LogInfo("Авторизация выполнена успешно");
            _logger.LogInfo($"User ID: {apiResponse.Value.CurrentUser?.Id}");
            _logger.LogInfo($"User Name: {apiResponse.Value.CurrentUser?.UserName}");
            _logger.LogInfo($"KB Short Name: {apiResponse.Value.CurrentUser?.KbShortName}");
            _logger.LogInfo($"Is Authenticated: {apiResponse.Value.CurrentUser?.IsAuthenticated}");

            return apiResponse.Value.AccessToken;
        }
    }

    /// <summary>
    /// Исключение, возникающее при ошибках авторизации
    /// </summary>
    public class AuthenticationException : Exception
    {
        public AuthenticationException(string message) : base(message) { }
        public AuthenticationException(string message, Exception innerException) : base(message, innerException) { }
    }
}
