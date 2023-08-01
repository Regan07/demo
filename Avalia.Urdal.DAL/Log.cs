using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.Lib
{
    public static class Log
    {
        static readonly object _locker = new object();

        static readonly string logPath = "c:/Api_Logs/digitool_live/db/";

        public static void Error(string logMessage)
        {
            isDirectoryExists();
            string logFilePath = Path.Combine(logPath, "Log_" + DateTime.Today.ToString("dd.MM.yyyy") + ".txt");
            lock (_locker)
            {
                File.AppendAllText(logFilePath,
                        string.Format("Logged on: {1} at: {2}{0}ERROR: {3}{0}--------------------{0}",
                        Environment.NewLine, DateTime.Now.ToLongDateString(),
                        DateTime.Now.ToLongTimeString(), logMessage));
            }
        }

        public static void Info(string logMessage)
        {
            isDirectoryExists();
            string logFilePath = Path.Combine(logPath, "Log_" + DateTime.Today.ToString("dd.MM.yyyy") + ".txt");
            lock (_locker)
            {
                File.AppendAllText(logFilePath,
                        string.Format("Logged on: {1} at: {2}{0}INFO: {3}{0}--------------------{0}",
                        Environment.NewLine, DateTime.Now.ToLongDateString(),
                        DateTime.Now.ToLongTimeString(), logMessage));
            }
        }

        public static void Warn(string logMessage)
        {
            isDirectoryExists();
            string logFilePath = Path.Combine(logPath, "Log_" + DateTime.Today.ToString("dd.MM.yyyy") + ".txt");
            lock (_locker)
            {
                File.AppendAllText(logFilePath,
                        string.Format("Logged on: {1} at: {2}{0}WARNING: {3}{0}--------------------{0}",
                        Environment.NewLine, DateTime.Now.ToLongDateString(),
                        DateTime.Now.ToLongTimeString(), logMessage));
            }
        }

        public static void isDirectoryExists()
        {
            string logFilePath = logPath;
            if (!Directory.Exists(logFilePath))
            {
                Directory.CreateDirectory(logFilePath);
            }
        }
    }
}
