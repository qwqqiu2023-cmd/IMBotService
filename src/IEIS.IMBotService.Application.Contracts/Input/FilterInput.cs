using IEIS.IMBotService.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Input
{
    public class FilterInput
    {
        /// <summary>
        /// 1:原生智能体
        /// 2:扩展智能体
        /// </summary>
        public RoleMenuType? Type { get; set; }
        public string Filter {  get; set; }
    }
}
