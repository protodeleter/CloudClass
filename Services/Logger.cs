using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace AvaloniaApplication1.Services
{
    public class Logger
    {
        static readonly string filePath = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "../../../Logs/app.log")
        );

        public Logger()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        }
        private static string GetFilePath([CallerFilePath] string path = "")
        {
            return path;
        }
        public static void Log(string message)
        {
            // Log to console
            // Log to file
            File.AppendAllText(filePath, $"[{DateTime.Now}] {message}{Environment.NewLine}");
        }

        public static void ClearLogs()
        {
            File.WriteAllText(filePath, "");
        }


        public static string GetLogs()
        {
            if (File.Exists(filePath))
            {
                string[] logLines = File.ReadAllLines(filePath);
               
                    return string.Join(Environment.NewLine, logLines);
            }

           return "Log file not found.";
        }
    }
}
