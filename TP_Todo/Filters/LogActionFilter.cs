using Microsoft.AspNetCore.Mvc.Filters;
using TP_Todo.Services;

namespace TP_Todo.Filters
{
    public class LogActionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var httpContext = context.HttpContext;
            string user = httpContext.Session.GetString("userLogged") ?? "Anonymous";
            string actionName = context.ActionDescriptor.DisplayName;
            FileLogger.Log(user, actionName);
        }
    }
}
