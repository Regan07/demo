using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib
{
    public static class Log
    {
        private static readonly ILogger _logger = LogManager.GetCurrentClassLogger();

        public static void Error(string logMessage)
        {
            _logger.Error(logMessage);
        }

        public static void Info(string logMessage)
        {
            _logger.Info(logMessage);
        }

        public static void Warn(string logMessage)
        {
            _logger.Warn(logMessage);
        }
    }
}
