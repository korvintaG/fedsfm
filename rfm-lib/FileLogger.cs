using System;
using System.IO;
using System.Linq;

namespace RfmLib
{
    /// <summary>
    /// Реализация логгера, записывающего в файл и консоль
    /// </summary>
    public class FileLogger : ILogger
    {
        private readonly string _logFileName;

        public FileLogger(string logFileName = "kfm.log")
        {
            _logFileName = logFileName ?? throw new ArgumentNullException(nameof(logFileName));
            
            // Очищаем старые логи при инициализации
            CleanupOldLogs();
        }

        public void LogInfo(string message)
        {
            LogMessage("INFO", message);
        }

        public void LogError(string message)
        {
            LogMessage("ERROR", message);
        }

        private void LogMessage(string level, string message)
        {
            try
            {
                // Проверяем и выполняем ротацию логов при необходимости
                RotateLogIfNeeded();
                
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string logEntry = $"[{timestamp}] [{level}] {message}";
                
                // Записываем в файл с добавлением в конец
                File.AppendAllText(_logFileName, logEntry + Environment.NewLine);
                
                // Также выводим в консоль для удобства разработки
                Console.WriteLine(logEntry);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка записи в лог файл: {ex.Message}");
            }
        }

        /// <summary>
        /// Выполняет ротацию логов, если файл существует и дата его создания не сегодняшняя
        /// </summary>
        private void RotateLogIfNeeded()
        {
            try
            {
                if (File.Exists(_logFileName))
                {
                    var fileInfo = new FileInfo(_logFileName);
                    var fileCreationDate = fileInfo.CreationTime.Date;
                    var today = DateTime.Today;

                    // Если файл был создан не сегодня, переименовываем его
                    if (fileCreationDate < today)
                    {
                        var directory = Path.GetDirectoryName(_logFileName);
                        var fileName = Path.GetFileNameWithoutExtension(_logFileName);
                        var fileExtension = Path.GetExtension(_logFileName);
                        
                        // Формируем новое имя файла с датой создания в формате dd.mm.yy
                        var dateString = fileCreationDate.ToString("dd.MM.yy");
                        var rotatedFileName = Path.Combine(
                            directory ?? "", 
                            $"{fileName}_{dateString}{fileExtension}"
                        );

                        // Переименовываем файл
                        File.Move(_logFileName, rotatedFileName);
                        
                        Console.WriteLine($"Лог файл переименован: {_logFileName} -> {rotatedFileName}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при ротации лог файла: {ex.Message}");
            }
        }

        /// <summary>
        /// Очищает старые лог файлы, оставляя только 10 самых свежих
        /// </summary>
        private void CleanupOldLogs()
        {
            try
            {
                var directory = Path.GetDirectoryName(_logFileName);
                var fileName = Path.GetFileNameWithoutExtension(_logFileName);
                var fileExtension = Path.GetExtension(_logFileName);

                // Если директория не указана, используем текущую
                if (string.IsNullOrEmpty(directory))
                {
                    directory = Directory.GetCurrentDirectory();
                }

                // Формируем паттерн поиска файлов логов
                var searchPattern = $"{fileName}*{fileExtension}";
                
                // Получаем все файлы логов в директории
                var logFiles = Directory.GetFiles(directory, searchPattern)
                    .Select(filePath => new FileInfo(filePath))
                    .OrderByDescending(file => file.CreationTime)
                    .ToList();

                // Если файлов больше 10, удаляем старые
                if (logFiles.Count > 10)
                {
                    var filesToDelete = logFiles.Skip(10);
                    int deletedCount = 0;

                    foreach (var file in filesToDelete)
                    {
                        try
                        {
                            File.Delete(file.FullName);
                            deletedCount++;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Не удалось удалить файл {file.Name}: {ex.Message}");
                        }
                    }

                    if (deletedCount > 0)
                    {
                        Console.WriteLine($"Удалено {deletedCount} старых лог файлов. Оставлено 10 самых свежих.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при очистке старых логов: {ex.Message}");
            }
        }
    }
}
