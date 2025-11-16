using System;

namespace BankingApp.Infrastructure.Services
{
    public class LoggingService
    {
        public void Info(string message) => Console.WriteLine($"[INFO] {DateTime.UtcNow:o} {message}");
        public void Error(string message, Exception? ex = null) => Console.WriteLine($"[ERROR] {DateTime.UtcNow:o} {message} {ex}");
    }
}
