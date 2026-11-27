using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FetchToAlignRT
{
    static class Logger
    {
        private static string _logFilePath;
        public static void Info(string message) => Log("INFO", message);
        public static void Debug(string message) => Log("DEBUG", message);
        public static void Warning(string message) => Log("WARN", message);
        public static void Error(string message) => Log("ERROR", message);
        public static void Initialize(string dir, string patId)
        {
            _logFilePath = Path.Combine(dir, "logs", $"{patId} - {DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss")}.txt");
        }
        private static void Log(string level, string message)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string msgOut = $"{timestamp} [{level}] {message}";
            //Console.WriteLine(msgOut);
            File.AppendAllText(_logFilePath, msgOut + "\n");
        }
    }
}