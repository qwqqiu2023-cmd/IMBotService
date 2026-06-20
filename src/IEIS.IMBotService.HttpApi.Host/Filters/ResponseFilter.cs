using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Volo.Abp.DependencyInjection;

namespace IEIS.IMBotService.HttpApi.Host.Filters
{
    /// <summary>
    /// 响应过滤器
    /// </summary>
    [Dependency(lifetime: ServiceLifetime.Scoped)]
    public class ResponseFilter: IResultFilter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void OnResultExecuted(ResultExecutedContext context)
        {

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        public void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.HttpContext.Response.StatusCode == 200)
            {
                if (context.Result != null)
                {
                    if (context.Result is EmptyResult)
                    {
                        context.Result = new OkObjectResult(new Result { Data = null });
                    }
                    else if (context.Result is ObjectResult)
                    {
                        var result = context.Result as ObjectResult;
                        if (result.StatusCode == 400)
                        {
                            context.Result = new OkObjectResult(new Result { Data = result.Value, Success = false });
                        }
                        else
                        {
                            context.Result = new OkObjectResult(new Result { Data = result.Value });
                        }

                    }
                }
            }
        }
    }
}
