using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace Common.Logging.Implementation
{


    public class LoggerService<T> : ILoggerService<T>
    {
        private readonly string _logPath;
        private readonly string _logContext;

       
        public LoggerService(IConfiguration configuration)
        {
            
            _logPath = configuration["CustomLoggingSettings:LogPath"]
                       ?? throw new InvalidOperationException("LogPath is not configured in appsettings.");

            _logContext = typeof(T).Name;
        }

        
        private void WriteLog(string level, string message, Exception? ex = null)
        {

            

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            var logEntry = $"{timestamp} [{level}] <{_logContext}>: {message}";

            if (ex != null)
            {
                logEntry += Environment.NewLine + $"Exception: {ex.Message}" +
                            Environment.NewLine + $"StackTrace: {ex.StackTrace}";
            }


            try
            {
                
                File.AppendAllText(_logPath, logEntry + Environment.NewLine);

                
                Console.WriteLine(logEntry);
            }
            catch (Exception writeEx)
            {
                
                Console.WriteLine($"[FATAL ERROR] Could not write to log file {_logPath}. Details: {writeEx.Message}");
            }
        }

       
        public void LogInfo(string message)
        {
            WriteLog("INFO", message);
        }

        public void LogError(string message, Exception? ex = null)
        {
            WriteLog("ERROR", message, ex);
        }

        public void LogWarning(string message)
        {
            WriteLog("WARNING", message);
        }
    }
}



