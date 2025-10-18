using System;
using System.Text.Json.Serialization;

namespace RfmLib
{
    /// <summary>
    /// Классы для десериализации JSON ответов API ФСФМ
    /// </summary>
    
    /// <summary>
    /// Ответ API авторизации
    /// </summary>
    public class ApiResponse
    {
        [JsonPropertyName("value")]
        public ValueData? Value { get; set; }
        
        [JsonPropertyName("success")]
        public bool Success { get; set; }
        
        [JsonPropertyName("error")]
        public string? Error { get; set; }
        
        [JsonPropertyName("errors")]
        public object[]? Errors { get; set; }
        
        [JsonPropertyName("hasErrors")]
        public bool HasErrors { get; set; }
    }

    /// <summary>
    /// Данные значения из ответа авторизации
    /// </summary>
    public class ValueData
    {
        [JsonPropertyName("currentUser")]
        public CurrentUser? CurrentUser { get; set; }
        
        [JsonPropertyName("accessToken")]
        public string? AccessToken { get; set; }
        
        [JsonPropertyName("refreshToken")]
        public object? RefreshToken { get; set; }
    }

    /// <summary>
    /// Информация о текущем пользователе
    /// </summary>
    public class CurrentUser
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
        
        [JsonPropertyName("userName")]
        public string? UserName { get; set; }
        
        [JsonPropertyName("kbShortName")]
        public string? KbShortName { get; set; }
        
        [JsonPropertyName("kbLoginType")]
        public int KbLoginType { get; set; }
        
        [JsonPropertyName("isAuthenticated")]
        public bool IsAuthenticated { get; set; }
    }

    /// <summary>
    /// Ответ API каталога подозрительных сделок
    /// </summary>
    public class CatalogResponse
    {
        [JsonPropertyName("date")]
        public DateTime Date { get; set; }
        
        [JsonPropertyName("isActive")]
        public bool IsActive { get; set; }
        
        [JsonPropertyName("idRecStatus")]
        public object? IdRecStatus { get; set; }
        
        [JsonPropertyName("idXml")]
        public string? IdXml { get; set; }
    }
}
