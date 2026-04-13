using AspDotNetDemo.Models;
using AspDotNetDemo.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AspDotNetDemo.Filters
{
    public class ValidateJobFilterAttribute:ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var job = context.ActionArguments["job"] as JobListing;
            if(job== null||job.Title==null|| job.Title.Length==0||job.Salary<=0||job.Company==null||job.Company.Length==0)
            {
                context.Result = new BadRequestObjectResult("Title and Company are required. Salary must be positive.");
            }
            return;
        }
    }
}
