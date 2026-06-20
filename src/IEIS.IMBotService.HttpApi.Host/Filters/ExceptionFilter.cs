using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using System.Data.Common;
using System.Text;
using Volo.Abp;
using Volo.Abp.AspNetCore.ExceptionHandling;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.DependencyInjection;
using Volo.Abp.ExceptionHandling;
using Volo.Abp.Http;
using Volo.Abp.Json;

namespace IEIS.IMBotService.HttpApi.Host.Filters
{
    /// <summary>
    /// 处理异常过滤器
    /// </summary>
    public class ExceptionFilter : IAsyncExceptionFilter, ITransientDependency
    {
        private readonly ILogger<ExceptionFilter> _logger;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="serviceScopeFactory"></param>
        public ExceptionFilter(ILogger<ExceptionFilter> logger, IServiceScopeFactory serviceScopeFactory)
        {
            _logger = logger;
            _serviceScopeFactory = serviceScopeFactory;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task OnExceptionAsync(ExceptionContext context)
        {
            if (!ShouldHandleException(context))
            {
                return;
            }

            await HandleAndWrapException(context);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        protected virtual bool ShouldHandleException(ExceptionContext context)
        {
            //TODO: Create DontWrap attribute to control wrapping..?

            if (context.ActionDescriptor.IsControllerAction() &&
                context.ActionDescriptor.HasObjectResult())
            {
                return true;
            }

            if (context.HttpContext.Request.CanAccept(MimeTypes.Application.Json))
            {
                return true;
            }

            if (context.HttpContext.Request.IsAjax())
            {
                return true;
            }

            return false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        protected virtual async Task HandleAndWrapException(ExceptionContext context)
        {
            //TODO: Trigger an AbpExceptionHandled event or something like that.

            context.HttpContext.Response.Headers.Append(AbpHttpConsts.AbpErrorFormat, "true");
            //context.HttpContext.Response.ContentType = MimeTypes.Application.Json;
            //context.HttpContext.Response.StatusCode = (int)context
            //    .GetRequiredService<IHttpExceptionStatusCodeFinder>()
            //    .GetStatusCode(context.HttpContext, context.Exception);
            context.HttpContext.Response.StatusCode = 200;
            var exceptionHandlingOptions = context.GetRequiredService<IOptions<AbpExceptionHandlingOptions>>().Value;
            var exceptionToErrorInfoConverter = context.GetRequiredService<IExceptionToErrorInfoConverter>();
            if (context.Exception is not OperationCanceledException)
            {
                var remoteServiceErrorInfo = new BotServiceErrorInfo(exceptionToErrorInfoConverter.Convert(context.Exception, options =>
                {
                    options.SendExceptionsDetailsToClients = true;
                    options.SendStackTraceToClients = true;
                }));

                if (context.Exception is UserFriendlyException)
                {
                    remoteServiceErrorInfo.Code = "400";
                    remoteServiceErrorInfo.Data = null;
                }

                context.Result = new ObjectResult(remoteServiceErrorInfo);

                var logLevel = context.Exception.GetLogLevel();

                var remoteServiceErrorInfoBuilder = new StringBuilder();
                remoteServiceErrorInfoBuilder.AppendLine($"---------- {nameof(BotServiceErrorInfo)} ----------");
                remoteServiceErrorInfoBuilder.AppendLine(context.GetRequiredService<IJsonSerializer>().Serialize(remoteServiceErrorInfo, indented: true));

                var logger = context.GetService<ILogger<ExceptionFilter>>(NullLogger<ExceptionFilter>.Instance);

                logger.LogWithLevel(logLevel, remoteServiceErrorInfoBuilder.ToString());

                logger.LogException(context.Exception, logLevel);
                await context.GetRequiredService<IExceptionNotifier>().NotifyAsync(new ExceptionNotificationContext(context.Exception));

                context.Exception = null; //Handled!
            }
        }
        
    }
}
