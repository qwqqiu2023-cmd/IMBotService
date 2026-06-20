using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Domain.Entities
{
    public class ChatGroup : IMEntityBase<long>
    {
        /// <summary>
        /// 群ID
        /// </summary>
        public string GroupId { get; set; }
        /// <summary>
        /// 群名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 群头像
        /// </summary>
        public virtual string PortraitUri { get; set; }
        /// <summary>
        /// 群主
        /// </summary>
        public long Owner { get; set; }
        /// <summary>
        /// 公告
        /// </summary>
        public string Announcement { get; set; }
        /// <summary>
        /// 是否激活
        /// </summary>
        public bool IsActived { get; set; }

        /// <summary>
        /// 群用户
        /// </summary>
        //public IList<GroupUser> GroupUsers { get; set; }
        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime UpdateDate { get; set; }
        public bool IsSilence { get; set; }
        public bool IsOutGroup { get; set; }
    }
}
