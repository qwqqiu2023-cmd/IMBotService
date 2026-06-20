using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Dto
{
    public class CloseApiPermissionDto
    {
        /// <summary>
        /// 目标机器人的 ID (比如 OA助理的ID)
        /// </summary>
        public long BotId { get; set; }
        /// <summary>
        /// 权限id
        /// </summary>
        public long ApiId {  get; set; }
    }
}
