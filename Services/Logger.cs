using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace AvaloniaApplication1.Services
{
    public class Logger
    {
        private readonly string _logFilePath;

        public Logger()
        {
            _logFilePath = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "../../../Logs/app.log")
            );

            Directory.CreateDirectory(Path.GetDirectoryName(_logFilePath)!);

        }

        private static string GetFilePath( [CallerFilePath] string path = "")
        {
            return path;
        }
        public void Log(string message)
        {
            // Log to console
            // Log to file
            File.AppendAllText(this._logFilePath, $"[{DateTime.Now}] {message}{Environment.NewLine}");
        }

        public string ReadLog()
        {
            if (File.Exists(this._logFilePath))
            {
                string logContent = File.ReadAllText(this._logFilePath);
                return logContent;
            }
            else
            {
                Console.WriteLine("Log file does not exist.");
                return string.Empty;
            }
        }

    }
}
