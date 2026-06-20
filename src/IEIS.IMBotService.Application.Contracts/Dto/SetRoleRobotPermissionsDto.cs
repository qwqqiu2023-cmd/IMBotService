using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Dto
{
    public class SetRoleRobotPermissionsDto
    {
        /// <summary>
        /// 角色
        /// </summary>
        public long RoleId { get; set; }
        /// <summary>
        /// 机器人应用Id
        /// </summary>
        public List<long> RobotIds { get; set; }
    }
}
