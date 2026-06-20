using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Dto
{
    public class AssignPermissionDto
    {
        /// <summary>
        /// 目标机器人的 ID (比如 OA助理的ID)
        /// </summary>
        public long BotId { get; set; }

        /// <summary>
        /// 用户在界面上最终勾选的所有权限的 ID 集合
        /// </summary>
        public List<long> SelectedApiIds { get; set; } = new List<long>();
    }
}
