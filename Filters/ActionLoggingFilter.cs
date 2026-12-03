using Microsoft.AspNetCore.Mvc.Filters;

namespace InterviewApi.Filters
{
    public class ActionLoggingFilter(ILogger<ActionLoggingFilter> logger) : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            logger.LogInformation($"{context.RouteData.Values["action"]!.ToString()} completed");
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            string controllerName = context.RouteData.Values["controller"]!.ToString() ?? "Controller name not found";
            string actionName = context.RouteData.Values["action"]!.ToString() ?? "Action name not found";

            logger.LogInformation($"{controllerName} : {actionName}");

            Dictionary<string, object?> argumentMap = new Dictionary<string, object?>();

            foreach(var arguments in context.ActionArguments)
            {
                logger.LogInformation($"{arguments.Key} {arguments.Value}");
            }


        }
    }
}
