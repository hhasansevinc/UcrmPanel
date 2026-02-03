using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Services;
using Serilog;

namespace Infrastructure.Services
{
    internal class LoggerService : ILoggerService
    {
        private readonly ILogger _logger;

        public LoggerService()
        {
            _logger = Log.Logger;
        }

        public void LogInfo(string message) => _logger.Information(message);
        public void LogWarn(string message) => _logger.Warning(message);
        public void LogError(string message) => _logger.Error(message);
        public void LogDebug(string message) => _logger.Debug(message);
    }
}
