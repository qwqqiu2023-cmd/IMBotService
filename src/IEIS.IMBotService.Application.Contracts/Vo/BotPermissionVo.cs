using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Vo
{
    public class BotPermissionVo
    {
        /// <summary>
        /// 属于哪个系统的
        /// </summary>
        public long SystemId { get; set; }
        /// <summary>
        /// 权限id
        /// </summary>
        public long ApiId { get; set; }
        /// <summary>
        /// 权限名称
        /// </summary>
        public string ApiName { get; set; }
        /// <summary>
        /// 是否开通
        /// </summary>
        public bool IsChecked {  get; set; }
        /// <summary>
        /// 接口
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }
    }
}
