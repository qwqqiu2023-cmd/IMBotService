using Qlz.IMWS.PackageModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Model
{
    public class ImSendEventArgs
    {
        /// <summary>
        /// 发送者UserId
        /// </summary>
        public UserDto SenderUser { get; set; }
        /// <summary>
        /// 接收者的客户端id
        /// </summary>
        public List<string> ReceiveSessionId { get; } = new List<string>();
        /// <summary>
        /// 接收者UserId
        /// </summary>
        public List<string> ReceiveUserId { get; } = new List<string>();
        /// <summary>
        /// Receive 服务器节点
        /// </summary>
        public string Server { get; }
        public ENotifyMode Mode { get; }
        /// <summary>
        /// 是否保存离线
        /// </summary>
        public bool IsSaveOffline { get; }
        /// <summary>
        /// 消息
        /// </summary>
        public object Message { get; }
        public ImSendEventArgs(string server, ENotifyMode mode, bool isSaveOffline, object message)
        {
            this.Server = server;
            this.Mode = mode;
            this.IsSaveOffline = isSaveOffline;
            this.Message = message;
        }
    }
}
