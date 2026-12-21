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
            string filePath = Path.GetFullPath("Logs/app.log");


            //Console.WriteLine(Path.GetFullPath());

            File.Create(filePath).Dispose();

        }
        private static string GetFilePath( [CallerFilePath] string path = "")
        {
            return path;
        }
        public static void Log(string message)
        {
            // Log to console
            // Log to file
            string logFilePath = "application.log";
            File.AppendAllText(logFilePath, $"[{DateTime.Now}] {message}{Environment.NewLine}");
        }

    }
}
