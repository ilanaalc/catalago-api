using Microsoft.AspNetCore.Mvc.Filters;

namespace CatalagoAPI.Filters
{
    public class ApiLoggingFilter : IActionFilter
    {
        private readonly ILogger<ApiLoggingFilter> _logger;

        public ApiLoggingFilter(ILogger<ApiLoggingFilter> logger)
        {
            _logger = logger;
        }


        public void OnActionExecuting(ActionExecutingContext context)
        {
            _logger.LogInformation("##############################");
            _logger.LogInformation("Executa um log antes da Action");
        }
        public void OnActionExecuted(ActionExecutedContext context)
        {
            _logger.LogInformation("##############################");
            _logger.LogInformation("Executa um log depois da Action");
        }
    }
}
