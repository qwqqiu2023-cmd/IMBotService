using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Dto
{
    public class SetUserRobotPermissionsDto
    {
        /// <summary>
        /// 用户
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 机器人应用Id
        /// </summary>
        public List<long> RobotIds { get; set; }
    }
}
