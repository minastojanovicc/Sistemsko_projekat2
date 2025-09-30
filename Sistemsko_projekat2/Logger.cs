using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;

namespace Sistemsko_projekat2
{
    public class Logger
    {
        private static readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);
        private static readonly string logFile = "server.log";

        
        public static async Task InfoAsync(string message)
        {
            await WriteLogAsync("INFO", message);
        }

      
        public static async Task ErrorAsync(string message)
        {
            await WriteLogAsync("ERROR", message);
        }

        private static async Task WriteLogAsync(string level, string message)
        {
            var logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}";

            await _lock.WaitAsync();  // zaključavanje za thread-sigurnost

            try
            {
                
                using (var writer = new StreamWriter(logFile, append: true))
                {
                    await writer.WriteLineAsync(logEntry);
                }
               Console.WriteLine(logEntry);

            }
            finally
            {
                _lock.Release();
            }

        }
    }
}
