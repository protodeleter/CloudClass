using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace AvaloniaApplication1.Services
{
    public class Logger
    {

        public Logger()
        {
            string filePath = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "../../../Logs/app.log")
            );

            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        }
        private static string GetFilePath( [CallerFilePath] string path = "")
        {
            return path;
        }
        public static void Log(string message)
        {
            // Log to console
            // Log to file
            string logFilePath = Path.GetFullPath("logs/app.log");
            File.AppendAllText(logFilePath, $"[{DateTime.Now}] {message}{Environment.NewLine}");
        }

    }
}
