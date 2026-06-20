using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace IEIS.IMBotService.Domain.Entities
{
    public class ApiPermission : Entity<long>
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public override long Id { get => base.Id; protected set => base.Id = value; }
        /// <summary>
        /// 系统
        /// </summary>
        public System System {  get; set; }
        /// <summary>
        /// 权限名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 接口
        /// </summary>
        public string Url {  get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Description {  get; set; }
        /// <summary>
        /// 创建人名字
        /// </summary>
        public string Creator { get; set; }
        public DateTime CreationTime { get; set; }

        /// <inheritdoc />
        public long? CreatorId { get; set; }
        public DateTime? LastModificationTime { get; set; }

        /// <inheritdoc />
        public long? LastModifierId { get; set; }

        // 关联机器人！
        public ICollection<RobotAgent> RobotAgents { get; set; }
    }
}
