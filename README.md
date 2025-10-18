# KFM - Клиент для работы с API ФСФМ

[![GitHub](https://img.shields.io/badge/GitHub-Repository-blue?style=flat-square&logo=github)](https://github.com/korvintaG/fedsfm)
[![Telegram](https://img.shields.io/badge/Telegram-Contact-blue?style=flat-square&logo=telegram)](https://t.me/KorvinTag)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat-square)](https://opensource.org/licenses/MIT)

## Описание

KFM (Клиент ФСФМ) - это .NET 6.0 решение для автоматизированной работы с API Федеральной службы по финансовому мониторингу (ФСФМ). Приложение позволяет получать и скачивать различные каталоги и файлы, связанные с финансовым мониторингом.

## Ссылки

- **GitHub Repository**: [https://github.com/korvintaG/fedsfm](https://github.com/korvintaG/fedsfm)
- **Telegram Contact**: [@KorvinTag](https://t.me/KorvinTag)

## Архитектура решения

Решение состоит из трех проектов:

- **`rfm-lib`** - Библиотека с основной логикой работы с API ФСФМ
- **`rfm-test`** - Консольное приложение для тестового контура
- **`rfm-prod`** - Консольное приложение для продакшн контура

## Возможности

### 🔐 Авторизация
- Автоматическая авторизация через API ФСФМ
- Поддержка сертификатной аутентификации
- Работа с токенами доступа

### 📋 Получение каталогов
- **TE2** - Перечень организаций и физических лиц, в отношении которых имеются сведения об их причастности к экстремистской деятельности или терроризму
- **TE21** - Расширенный перечень экстремистов и террористов (только продакшн)
- **MVK** - Список лиц, в отношении которых действует решение Комиссии о замораживании (блокировании) денежных средств
- **UN** - Перечни организаций и физических лиц, связанных с терроризмом (только продакшн)

### 📁 Скачивание файлов
- Автоматическое скачивание ZIP-архивов с данными
- Скачивание XML-файлов с детальной информацией
- Сохранение файлов с датированными именами

### 📊 Логирование
- Подробное логирование всех операций
- Автоматическая ротация логов (как в Linux)
- Очистка старых лог-файлов (оставляется 10 самых свежих)
- Двойной вывод: в файл и консоль

### 🔧 Конфигурация
- Гибкая настройка через `appsettings.json`
- Поддержка тестового и продакшн окружений
- Безопасное хранение учетных данных
- Шаблоны конфигурации для новых разработчиков

## Структура проекта

```
KFM/
├── rfm-lib/                    # Основная библиотека
│   ├── AppSettings.cs          # Настройки приложения
│   ├── AuthenticationService.cs # Сервис авторизации
│   ├── ConfigurationService.cs # Сервис конфигурации
│   ├── Fedsfm.cs              # Основной класс для работы с API
│   ├── APIFedsfm.cs           # Расширенный API класс
│   ├── FileLogger.cs          # Логгер с ротацией
│   ├── HttpLogger.cs          # HTTP логгер
│   ├── Models.cs              # Модели данных
│   └── rfm-constants.cs       # Константы API
├── rfm-test/                   # Тестовое приложение
│   ├── Program.cs             # Точка входа для тестов
│   ├── appsettings.json       # Конфигурация тестов
│   └── appsettings.template.json # Шаблон конфигурации
├── rfm-prod/                   # Продакшн приложение
│   ├── Program.cs             # Точка входа для продакшн
│   ├── appsettings.json       # Конфигурация продакшн
│   └── appsettings.template.json # Шаблон конфигурации
└── README.md                   # Документация
```

## Установка и настройка

### Предварительные требования
- .NET 6.0 SDK или выше
- Действующий сертификат для работы с API ФСФМ
- Учетные данные для доступа к API

### Настройка конфигурации

1. **Скопируйте шаблон конфигурации:**
   ```bash
   cp appsettings.template.json appsettings.json
   ```

2. **Заполните настройки в `appsettings.json`:**
   ```json
   {
     "Credentials": {
       "UserName": "ваш_логин",
       "Password": "ваш_пароль"
     },
     "Certificate": {
       "SerialNumber": "серийный_номер_сертификата",
       "StoreLocation": "CurrentUser",
       "StoreName": "My"
     },
     "Logging": {
       "LogFileName": "kfm.log"
     }
   }
   ```

### Сборка проекта

```bash
# Сборка всего решения
dotnet build

# Сборка конкретного проекта
dotnet build rfm-test/rfm-test.csproj
dotnet build rfm-prod/rfm-prod.csproj
```

## Использование

### Тестовый контур

```bash
cd rfm-test
dotnet run
```

### Продакшн контур

```bash
cd rfm-prod
dotnet run
```

## API Endpoints

### Тестовый контур
- Авторизация: `/api/auth/test`
- Каталог TE2: `/api/catalog/te2/test`
- Каталог MVK: `/api/catalog/mvk/test`
- Файлы: соответствующие endpoints для скачивания

### Продакшн контур
- Авторизация: `/api/auth`
- Каталог TE2: `/api/catalog/te2`
- Каталог TE21: `/api/catalog/te21`
- Каталог MVK: `/api/catalog/mvk`
- Каталог UN: `/api/catalog/un`
- Файлы: соответствующие endpoints для скачивания

## Логирование

### Автоматическая ротация логов
- При запуске приложения проверяется дата создания лог-файла
- Если файл создан не сегодня, он переименовывается в формат `kfm_dd.mm.yy.log`
- Создается новый лог-файл для текущего дня

### Очистка старых логов
- При запуске приложения удаляются старые лог-файлы
- Остается только 10 самых свежих файлов
- Предотвращает переполнение диска

### Формат логов
```
[2024-12-15 10:30:45] [INFO] === ЗАПУСК ПРИЛОЖЕНИЯ KFM ===
[2024-12-15 10:30:46] [INFO] === ВЫПОЛНЕНИЕ АВТОРИЗАЦИИ ===
[2024-12-15 10:30:47] [INFO] ✅ Авторизация выполнена успешно
```

## Безопасность

- Учетные данные хранятся в `appsettings.json` (исключены из Git)
- Используется сертификатная аутентификация
- Все HTTP-запросы логируются для аудита
- Поддержка HTTPS для всех API вызовов

## Разработка

### Добавление новых API endpoints
1. Добавьте константы в `rfm-constants.cs`
2. Обновите `AppSettings.cs` с новыми URL
3. Реализуйте методы в `APIFedsfm.cs`

### Добавление новых типов каталогов
1. Создайте методы получения каталога
2. Создайте методы скачивания файлов
3. Обновите `Program.cs` в соответствующих проектах

## Troubleshooting

### Ошибки авторизации
- Проверьте правильность учетных данных
- Убедитесь, что сертификат установлен в хранилище
- Проверьте серийный номер сертификата

### Ошибки скачивания файлов
- Убедитесь, что авторизация прошла успешно
- Проверьте доступность API endpoints
- Проверьте логи для детальной информации

### Проблемы с логами
- Проверьте права на запись в директорию
- Убедитесь, что файл не заблокирован другим процессом

## Лицензия

Этот проект распространяется под лицензией MIT. См. файл [LICENSE](LICENSE) для получения дополнительной информации.

```
MIT License

Copyright (c) 2024 KFM Project

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## Поддержка

Для получения поддержки:
- Создайте [Issue](https://github.com/korvintaG/fedsfm/issues) для сообщения об ошибках
- Создайте [Pull Request](https://github.com/korvintaG/fedsfm/pulls) для предложения улучшений
- Свяжитесь с автором в [Telegram](https://t.me/KorvinTag)

## Вклад в проект

Мы приветствуем вклад в развитие проекта! Пожалуйста:

1. Форкните репозиторий
2. Создайте ветку для вашей функции (`git checkout -b feature/AmazingFeature`)
3. Зафиксируйте изменения (`git commit -m 'Add some AmazingFeature'`)
4. Отправьте в ветку (`git push origin feature/AmazingFeature`)
5. Откройте Pull Request

