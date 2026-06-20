using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Vo
{
    public class AllSystemPermission
    {
        /// <summary>
        /// 
        /// </summary>
        public List<(long,string)> Systems {  get; set; }
        public List<BotPermissionVo> Permissions { get; set; }
    }
}
