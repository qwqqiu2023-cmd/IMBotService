using IEIS.IMServer.Domain.Shared.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Volo.Abp.Auditing;

namespace IEIS.IMBotService.Domain.Entities;

public class GroupChatMessage : IMEntityBase<string>, IDeletionAuditedObject
{
    public GroupChatMessage(string id) : base(id)
    {
    }
    /// <summary>
    /// 发送者
    /// </summary>
    public string SendUserId { get; set; }
    /// <summary>
    /// 目标群组id
    /// </summary>
    public string GroupId { get; set; }

    [Column(TypeName = "jsonb")]
    public string ContentJson { get; set; }
    /// <summary>
    /// 描述
    /// 用来搜索用的
    /// 文本信息/图片名字/文件名字
    /// </summary>
    public string Describe { get; set; }
    /// <summary>
    /// 发送时间
    /// </summary>
    public DateTime SendTime { get; set; }
    /// <summary>
    /// 发送时间戳
    /// </summary>
    public long SendTimeStamp { get; set; }
    /// <summary>
    /// 是否撤回消息
    /// </summary>
    public bool IsRecall { get; set; }
    /// <summary>
    /// 消息Id
    /// </summary>
    public string MessageId { get; set; }
    /// <summary>
    /// 会话类型 1.个人对个人消息   2.群消息
    /// </summary>
    public ConversationType ConversationType { get; set; }
    /// <summary>
    /// 消息类型
    /// </summary>
    public ContentType ContentType { get; set; }
    /// <summary>
    /// 群成员userId
    /// </summary>
    public string ToUserIds { get; set; }
    /// <summary>
    /// 控制哪些群成员显示
    /// </summary>
    public List<string> MessageUser { get; set; }
    /// <summary>
    /// 用来统计需要读消息人员
    /// </summary>
    public List<string> ReadUser { get; set; }
    /// <summary>
    /// 已读数量
    /// </summary>
    public int ReadCount { get; set; }
    /// <summary>
    /// 是否全部已读
    /// </summary>
    public bool IsAllRead { get; set; }

    public long? DeleterId { get; set; }

    public DateTime? DeletionTime { get; set; }

    public bool IsDeleted { get; set; }
    /// <summary>
    /// 发送者类型
    /// 分用户、消息推送、机器人
    /// </summary>
    public GroupSendType SendType { get; set; }
}
