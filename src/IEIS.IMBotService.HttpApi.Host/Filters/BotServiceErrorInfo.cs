using Volo.Abp.Http;

namespace IEIS.IMBotService.HttpApi.Host.Filters
{
    /// <summary>
    /// 处理返回异常
    /// </summary>
    public class BotServiceErrorInfo: RemoteServiceErrorInfo
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="remoteServiceErrorInfo"></param>
        public BotServiceErrorInfo(RemoteServiceErrorInfo remoteServiceErrorInfo)
        {
            Code = remoteServiceErrorInfo.Code;
            Message = remoteServiceErrorInfo.Message;
            ValidationErrors = remoteServiceErrorInfo.ValidationErrors;
            Details = remoteServiceErrorInfo.Details;
            Data = remoteServiceErrorInfo.Data;
        }
        /// <summary>
        /// 返回成功/失败
        /// </summary>
        public virtual bool Success { get; set; } = false;
    }
}
