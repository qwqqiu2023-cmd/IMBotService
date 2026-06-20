using IEIS.IMBotService.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Vo
{
    public class RobotRoleVo
    {
        /// <summary>
        /// 机器人类型
        /// </summary>
        public RoleMenuType Type { get; set; }
        /// <summary>
        /// 机器人Id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 机器人名字
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 父级id
        /// </summary>
        public long? ParentId { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int DisplayOrder { get; set; }
        /// <summary>
        /// 是否勾选
        /// </summary>
        public bool IsCheck { get; set; }
        /// <summary>
        /// 子集
        /// </summary>
        public List<RobotRoleVo> Children { get; set; }
    }
}
