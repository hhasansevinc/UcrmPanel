using System.Text.Json;
using Application.Services;
using MediatR;

namespace Application.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : class , IRequest<TResponse>
    {
        private readonly ILoggerService _logger;
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = false,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        public LoggingBehavior(ILoggerService logger)
        {
            _logger = logger;
        }
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;
            var requestData = JsonSerializer.Serialize(request, _jsonOptions);
            try
            {
                _logger.LogInfo($"İstek Alındı: {requestName} - Veri: {requestData}");
                var response = await next();
                var responseData = JsonSerializer.Serialize(response, _jsonOptions); 
                _logger.LogInfo($"İstek Tamamlandı: {requestName} - Cevap: {responseData}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception in {requestName}: {ex.Message} - StackTrace : {ex.StackTrace} - InnerException  {ex.InnerException}");
                throw;
            }
        }
    }
}
