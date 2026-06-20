using IEIS.IMBotService.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Input
{
    public class CreateBotInput
    {
        /// <summary>
        /// 名称
        /// </summary>
        [Required(ErrorMessage = "名称不能为空")]
        public string Name { get; set; }
        /// <summary>
        /// 说明
        /// </summary>
        [Required(ErrorMessage = "说明不能为空")]
        public string Description { get; set; }
        /// <summary>
        /// 边界描述
        /// </summary>
        [Required(ErrorMessage = "边界描述不能为空")]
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
