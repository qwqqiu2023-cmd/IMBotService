using IEIS.IMBotService.Application.Contracts.Model;
using IEIS.IMBotService.Domain.Shared;
using IEIS.IMServer.Domain.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Vo;

public class MessageAckVo
{
    /// <summary>
    /// 消息id
    /// </summary>
    public ResMessage Message { get; set; }
    /// <summary>
    /// 发送状态
    /// </summary>
    public EPubAckStatus Status { get; set; }
    /// <summary>
    /// 错误提示
    /// </summary>
    public string ErrorMessage { get; set; }
}
