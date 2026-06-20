using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Domain.Entities;

public class PcConversation : IMEntityBase<string>
{
    public PcConversation(string id) : base(id)
    {
    }
    public string Title { get; set; }
    /// <summary>
    /// 目标id
    /// </summary>
    public string TargetId { get; set; }
    /// <summary>
    /// 私聊  群聊 通知信息 ？？？？
    /// </summary>
    public int ConversationType { get; set; }
    public long OwnerId { get; set; }
    public bool IsHide { get; set; }
    public bool IsTop { get; set; }
    public bool IsUndisturb { get; set; }
    public bool IsSave { get; set; }
    public int? UnreadCount { get; set; }

    public DateTime? UpdateDate { get; set; }
    /// <summary>
    /// 更新时间戳
    /// 用来排序
    /// </summary>
    public long UpdateTimeStamp { get; set; }
    public string LastMessageJson { get; set; }
    /// <summary>
    /// 头像
    /// </summary>
    public string Avatar { get; set; }
    /// <summary>
    /// @谁
    /// </summary>
    public string AtDesc { get; set; }
}
