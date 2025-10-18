using System;

namespace RfmLib
{
    /// <summary>
    /// Настройки приложения
    /// </summary>
    public class AppSettings
    {
        public ApiSettings ApiSettings { get; set; } = new();
        public Credentials Credentials { get; set; } = new();
        public Certificate Certificate { get; set; } = new();
        public Logging Logging { get; set; } = new();
    }

    /// <summary>
    /// Настройки API
    /// </summary>
    public class ApiSettings
    {
        public string BaseUrl { get; set; } = RfmConstants.BaseUrl;
        public string TestAuthenticateEndpoint { get; set; } = RfmConstants.TestEndpoints.Authenticate;
        public string TestTe2CatalogEndpoint { get; set; } = RfmConstants.TestEndpoints.Te2Catalog;
        public string TestTe2FileEndpoint { get; set; } = RfmConstants.TestEndpoints.Te2File;
        public string TestMvkCatalogEndpoint { get; set; } = RfmConstants.TestEndpoints.MvkCatalog;
        public string TestMvkZipFileEndpoint { get; set; } = RfmConstants.TestEndpoints.MvkZipFile;
        public string TestMvkFileEndpoint { get; set; } = RfmConstants.TestEndpoints.MvkFile;
        
        // Продакшн эндпоинты
        public string ProdAuthenticateEndpoint { get; set; } = RfmConstants.ProdEndpoints.Authenticate;
        public string ProdTe2CatalogEndpoint { get; set; } = RfmConstants.ProdEndpoints.Te2Catalog;
        public string ProdTe2FileEndpoint { get; set; } = RfmConstants.ProdEndpoints.Te2File;
        public string ProdTe21CatalogEndpoint { get; set; } = RfmConstants.ProdEndpoints.Te21Catalog;
        public string ProdTe21FileEndpoint { get; set; } = RfmConstants.ProdEndpoints.Te21File;
        public string ProdMvkCatalogEndpoint { get; set; } = RfmConstants.ProdEndpoints.MvkCatalog;
        public string ProdMvkZipFileEndpoint { get; set; } = RfmConstants.ProdEndpoints.MvkZipFile;
        public string ProdMvkFileEndpoint { get; set; } = RfmConstants.ProdEndpoints.MvkFile;
        public string ProdUnCatalogEndpoint { get; set; } = RfmConstants.ProdEndpoints.UnCatalog;
        public string ProdUnFileEndpoint { get; set; } = RfmConstants.ProdEndpoints.UnFile;
        /// <summary>
        /// Полный URL для авторизации (тестовая версия)
        /// </summary>
        public string TestAuthenticateUrl => $"{BaseUrl}{TestAuthenticateEndpoint}";
        
        /// <summary>
        /// Полный URL для каталога экстремистов и террористов (тестовая версия)
        /// </summary>
        public string TestTe2CatalogUrl => $"{BaseUrl}{TestTe2CatalogEndpoint}";

        /// <summary>
        /// Полный URL для каталога лиц с замороженными средствами
        /// </summary>
        public string TestMvkCatalogUrl => $"{BaseUrl}{TestMvkCatalogEndpoint}";
        
        /// <summary>
        /// Полный URL для файла Перечня организаций и физических лиц, в отношении которых имеются сведения об их причастности к экстремистской деятельности или терроризму (тестовая версия)
        /// </summary>
        public string TestTe2FileUrl => $"{BaseUrl}{TestTe2FileEndpoint}";

        /// <summary>
        /// Полный URL для файла лиц с замороженными средствами (тестовая версия)
        /// </summary>
        public string TestMvkZipFileUrl => $"{BaseUrl}{TestMvkZipFileEndpoint}";

        /// <summary>
        /// Полный URL для файла лиц с замороженными средствами (тестовая версия)
        /// </summary>
        public string TestMvkFileUrl => $"{BaseUrl}{TestMvkFileEndpoint}";

        // Продакшн URL
        /// <summary>
        /// Полный URL для авторизации (продакшн)
        /// </summary>
        public string ProdAuthenticateUrl => $"{BaseUrl}{ProdAuthenticateEndpoint}";
        
        /// <summary>
        /// Полный URL для каталога организаций и физических лиц, в отношении которых имеются сведения об их причастности к экстремистской деятельности или терроризму (продакшн)
        /// </summary>
        public string ProdTe2CatalogUrl => $"{BaseUrl}{ProdTe2CatalogEndpoint}";

        /// <summary>
        /// Полный URL для каталога организаций и физических лиц, в отношении которых имеются сведения об их причастности к экстремистской деятельности или терроризму (продакшн)
        /// </summary>
        public string ProdTe21CatalogUrl => $"{BaseUrl}{ProdTe21CatalogEndpoint}";


        /// <summary>
        /// Полный URL для каталога списка лиц, в отношении которых действует решение Комиссии о замораживании (блокировании) принадлежащих им денежных средств или иного имущества (продакшн)
        /// </summary>
        public string ProdMvkCatalogUrl => $"{BaseUrl}{ProdMvkCatalogEndpoint}";
        
        /// <summary>
        /// Полный URL для файла Перечня организаций и физических лиц, в отношении которых имеются сведения об их причастности к экстремистской деятельности или терроризму (продакшн)
        /// </summary>
        public string ProdTe2FileUrl => $"{BaseUrl}{ProdTe2FileEndpoint}";

        /// <summary>
        /// Полный URL для файла Перечня организаций и физических лиц, в отношении которых имеются сведения об их причастности к экстремистской деятельности или терроризму (продакшн)
        /// </summary>
        public string ProdTe21FileUrl => $"{BaseUrl}{ProdTe21FileEndpoint}";


        /// <summary>
        /// Полный URL для ZIP файла списка лиц, в отношении которых действует решение Комиссии о замораживании (блокировании) принадлежащих им денежных средств или иного имущества (продакшн)
        /// </summary>
        public string ProdMvkZipFileUrl => $"{BaseUrl}{ProdMvkZipFileEndpoint}";

        /// <summary>
        /// Полный URL для XML файла списка лиц, в отношении которых действует решение Комиссии о замораживании (блокировании) принадлежащих им денежных средств или иного имущества (продакшн)
        /// </summary>
        public string ProdMvkFileUrl => $"{BaseUrl}{ProdMvkFileEndpoint}";

        /// <summary>
        /// Полный URL для каталога организаций и физических лиц, включенных в перечни организаций и физических лиц, связанных с терроризмом или с распространением оружия массового уничтожения, составляемые в соответствии с решениями Совета Безопасности ООН (англоязычная версия перечня) (продакшн)
        /// </summary>
        public string ProdUnCatalogUrl => $"{BaseUrl}{ProdUnCatalogEndpoint}";

        /// <summary>
        /// Полный URL для файла организаций и физических лиц, включенных в перечни организаций и физических лиц, связанных с терроризмом или с распространением оружия массового уничтожения, составляемые в соответствии с решениями Совета Безопасности ООН (англоязычная версия перечня) (продакшн)
        /// </summary>
        public string ProdUnFileUrl => $"{BaseUrl}{ProdUnFileEndpoint}";
    }

    /// <summary>
    /// Учетные данные
    /// </summary>
    public class Credentials
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    /// <summary>
    /// Настройки сертификата
    /// </summary>
    public class Certificate
    {
        public string SerialNumber { get; set; } = string.Empty;
        public string StoreLocation { get; set; } = "CurrentUser";
        public string StoreName { get; set; } = "My";
    }

    /// <summary>
    /// Настройки логирования
    /// </summary>
    public class Logging
    {
        public string LogFileName { get; set; } = "kfm.log";
    }
}
