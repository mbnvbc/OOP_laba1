using System;
using System.IO;
using System.Text;

namespace Lab1_Task2
{
    // ================================================================
    // Интерфейс продукта
    // ================================================================
    public interface ILogger
    {
        void Log(string message);
    }

    // ================================================================
    // Конкретные продукты
    // ================================================================

    //Логгер, выводящий сообщения в консоль.
    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[Console] {DateTime.Now:HH:mm:ss}: {message}");
        }
    }

    //Логгер, записывающий сообщения в файл.
    public class FileLogger : ILogger
    {
        private readonly string _filePath;

        public FileLogger(string filePath)
        {
            _filePath = filePath;
        }

        public void Log(string message)
        {
            try
            {
                File.AppendAllText(_filePath,
                    $"[File] {DateTime.Now:yyyy-MM-dd HH:mm:ss}: {message}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка записи в файл: {ex.Message}");
            }
        }
    }

    //Логгер, имитирующий отправку сообщений на удалённый сервер.
    public class RemoteLogger : ILogger
    {
        private readonly string _serverUrl;

        public RemoteLogger(string serverUrl)
        {
            _serverUrl = serverUrl;
        }

        public void Log(string message)
        {
            Console.WriteLine($"[Remote -> {_serverUrl}] {DateTime.Now:HH:mm:ss}: {message} (отправлено)");
        }
    }

    // ================================================================
    // Абстрактная фабрика (создатель)
    // ================================================================
    public abstract class LoggerFactory
    {
        //Фабричный метод — создаёт логгер.
        public abstract ILogger CreateLogger();

        //Метод, использующий фабричный метод для логирования сообщения.
        public void WriteLog(string message)
        {
            ILogger logger = CreateLogger();
            logger.Log(message);
        }
    }

    // ================================================================
    // Конкретные фабрики
    // ================================================================

    public class ConsoleLoggerFactory : LoggerFactory
    {
        public override ILogger CreateLogger()
        {
            return new ConsoleLogger();
        }
    }

    public class FileLoggerFactory : LoggerFactory
    {
        private readonly string _defaultPath;

        public FileLoggerFactory(string defaultPath)
        {
            _defaultPath = defaultPath;
        }

        public override ILogger CreateLogger()
        {
            return new FileLogger(_defaultPath);
        }
    }

    public class RemoteLoggerFactory : LoggerFactory
    {
        private readonly string _serverUrl;

        public RemoteLoggerFactory(string serverUrl)
        {
            _serverUrl = serverUrl;
        }

        public override ILogger CreateLogger()
        {
            return new RemoteLogger(_serverUrl);
        }
    }

    // ================================================================
    // Клиентский код
    // ================================================================
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== ЛАБОРАТОРНАЯ РАБОТА №1. ЗАДАНИЕ №2 ===");
            Console.WriteLine("=== Шаблон «Фабричный метод» (Вариант 1) ===\n");

            // Способ 1: Клиент получает продукт через CreateLogger() и вызывает Log() напрямую
            Console.WriteLine("--- Способ 1: Прямая работа с ILogger ---\n");

            LoggerFactory consoleFactory = new ConsoleLoggerFactory();
            ILogger consoleLogger = consoleFactory.CreateLogger();
            consoleLogger.Log("Система запущена (прямой вызов Log).");
            consoleLogger.Log("Выполняется обработка данных (прямой вызов Log).");

            // Способ 2: Клиент использует WriteLog (обёртка внутри фабрики)
            Console.WriteLine("\n--- Способ 2: Использование WriteLog ---\n");

            LoggerFactory fileFactory = new FileLoggerFactory("application.log");
            fileFactory.WriteLog("Пользователь вошёл в систему.");
            fileFactory.WriteLog("Загружен модуль отчётов.");
            Console.WriteLine("Сообщения записаны в файл 'application.log'.");

            LoggerFactory remoteFactory = new RemoteLoggerFactory("https://logs.example.com/api");
            remoteFactory.WriteLog("Критическая ошибка в модуле оплаты.");
            remoteFactory.WriteLog("Сервис перезапущен.");

            // Способ 3: Полиморфизм фабрик
            Console.WriteLine("\n--- Способ 3: Полиморфизм фабрик ---");

            LoggerFactory[] factories = new LoggerFactory[]
            {
                new ConsoleLoggerFactory(),
                new FileLoggerFactory("application.log"),
                new RemoteLoggerFactory("https://logs.example.com/api")
            };

            foreach (LoggerFactory factory in factories)
            {
                factory.WriteLog("Сообщение через полиморфную фабрику.");
            }

            Console.WriteLine("\n=== ДЕМОНСТРАЦИЯ ЗАВЕРШЕНА ===");
            Console.ReadKey();
        }
    }
}