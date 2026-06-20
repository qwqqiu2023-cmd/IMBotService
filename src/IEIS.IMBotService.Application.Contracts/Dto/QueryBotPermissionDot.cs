using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Dto
{
    public class QueryBotPermissionDot
    {
        [Required(ErrorMessage = "机器人应用Id不能为空")]
        public long? BotId { get; set; }
        /// <summary>
        /// 按名称模糊搜索
        /// </summary>
        public string Filter {  get; set; }
        /// <summary>
        /// 按系统搜索
        /// </summary>
        public long? SystemId {  get; set; }
    }
}
