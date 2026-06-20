using IEIS.IMBotService.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Dto
{
    public class EditBotDto
    {
        public long Id { get; set; }
        public string BotName { get; set; }
        /// <summary>
        /// 描述
        /// 描述给用户看的
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 职责边界
        /// 描述给智能体看的
        /// </summary>
        public string JobDescription { get; set; }
        /// <summary>
        /// 图标枚举
        /// 当图标是内置图标时图标颜色和图标名字字段有效
        /// 当图标是自定义图标时IconFileId字段表示上传的文件Id
        /// </summary>
        public BotIconType IconType { get; set; }
        /// <summary>
        /// 图标颜色
        /// </summary>
        public string IconColor { get; set; }
        /// <summary>
        /// 图标名字
        /// </summary>
        public string IconName { get; set; }
        /// <summary>
        /// 自定义图标文件FileId
        /// </summary>
        public long? IconFileId { get; set; }
    }
}
