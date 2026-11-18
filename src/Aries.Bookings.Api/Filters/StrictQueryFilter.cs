using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Aries.Bookings.Api.Filters;

/// <summary>API-3: a query parameter the action does not bind is a 400 shape error naming it (api-contract C2.6).</summary>
public sealed class StrictQueryFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var known = context.ActionDescriptor.Parameters
            .Where(parameter => parameter.BindingInfo?.BindingSource == BindingSource.Query)
            .Select(parameter => parameter.BindingInfo?.BinderModelName ?? parameter.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var modelState = new ModelStateDictionary();
        foreach (var name in context.HttpContext.Request.Query.Keys.Where(name => !known.Contains(name)))
        {
            modelState.AddModelError(name, $"Unknown query parameter '{name}'. Remove it and try again.");
        }

        if (modelState.IsValid)
        {
            return;
        }

        var factory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
        var problem = factory.CreateValidationProblemDetails(context.HttpContext, modelState);
        context.Result = new BadRequestObjectResult(problem);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
