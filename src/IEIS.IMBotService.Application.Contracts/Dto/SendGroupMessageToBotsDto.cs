using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Dto;

public class SendGroupMessageToBotsDto
{
    /// <summary>
    /// Text/Image/Mixed
    /// </summary>
    public string MessageType { get; set; }
    /// <summary>
    /// 图片
    /// </summary>
    public List<ImageMedia> ImageAttachments { get; set; }
    /// <summary>
    /// 发送的消息
    /// </summary>
    public string Text { get; set; }
    /// <summary>
    /// 机器人id
    /// 可多个
    /// </summary>
    public List<string> BotIds { get; set; }
    /// <summary>
    /// 群组id
    /// </summary>
    public string GroupId { get; set; }
    /// <summary>
    /// 群组名称
    /// </summary>
    public string GroupName { get; set; }
    /// <summary>
    /// 消息id
    /// </summary>
    public string MessageId { get; set; }
}
