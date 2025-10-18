namespace RfmLib
{
    /// <summary>
    /// Константы для работы с API ФСФМ
    /// </summary>
    public static class RfmConstants
    {
        /// <summary>
        /// Базовый URL API ФСФМ
        /// </summary>
        public const string BaseUrl = "https://portal.fedsfm.ru:8081/Services/fedsfm-service";

        /// <summary>
        /// Тестовые эндпоинты API
        /// </summary>
        public static class TestEndpoints
        {
            public const string Authenticate = "/test-contur/authenticate";
            public const string Te2Catalog = "/test-contur/suspect-catalogs/current-te2-catalog";
            public const string Te2File = "/test-contur/suspect-catalogs/current-te2-file";
            public const string MvkCatalog = "/test-contur/suspect-catalogs/current-mvk-catalog";
            public const string MvkZipFile = "/test-contur/suspect-catalogs/current-mvk-file-zip";
            public const string MvkFile = "/test-contur/suspect-catalogs/mvk-catalog-file";
        }

        /// <summary>
        /// Продакшн эндпоинты API
        /// </summary>
        public static class ProdEndpoints
        {
            public const string Authenticate = "/authenticate";
            public const string Te2Catalog = "/suspect-catalogs/current-te2-catalog";
            public const string Te2File = "/suspect-catalogs/current-te2-file";
            public const string Te21Catalog = "/suspect-catalogs/current-te21-catalog";
            public const string Te21File = "/suspect-catalogs/current-te21-file";
            public const string MvkCatalog = "/suspect-catalogs/current-mvk-catalog";
            public const string MvkZipFile = "/suspect-catalogs/current-mvk-file-zip";
            public const string MvkFile = "/suspect-catalogs/mvk-catalog-file";
            public const string UnCatalog = "/suspect-catalogs/current-un-catalog";
            public const string UnFile = "/suspect-catalogs/current-un-file";
        }
    }
}
