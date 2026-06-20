using IEIS.IMBotService.Domain.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace IEIS.IMBotService.Domain.Entities
{
    public class ExternalApplication : FullAuditedAggregateRoot<long>, IMultiTenant
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public override long Id { get => base.Id; protected set => base.Id = value; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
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
        /// <summary>
        /// 简介
        /// </summary>
        public string Introduction {  get; set; }
        /// <summary>
        /// 完整的地址
        /// </summary>
        public string Url {  get; set; }
        /// <summary>
        /// 租户/企业id
        /// </summary>
        public long? TenantId { get; set; }
        /// <summary>
        /// 创建人名字
        /// </summary>
        public string Creator { get; set; }
    }
}
