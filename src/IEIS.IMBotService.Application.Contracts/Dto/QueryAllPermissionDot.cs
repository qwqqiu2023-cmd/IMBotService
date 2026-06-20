using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Dto
{
    public class QueryAllPermissionDot
    {
        [Required(ErrorMessage = "机器人应用Id不能为空")]
        public long? BotId { get; set; }
        /// <summary>
        /// 按名称模糊搜索
        /// </summary>
        public string Filter { get; set; }
        /// <summary>
        /// 查权限名称或者查Url
        /// </summary>
        public ActivatePermissionType Type { get; set; }
    }
    public enum ActivatePermissionType
    {
        Name,
        Url
    }
}
