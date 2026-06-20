using IEIS.IMBotService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.EntityFrameworkCore
{
    public static class ModelBuilderIndexExtensions
    {
        public static void ConfigureRobotAgentEntity(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RobotAgent>(b =>
            {
                b.HasIndex(r => r.AppId).IsUnique(); // 设置唯一索引

            });
        }
        //public static void ConfigurePermissionEntity(this ModelBuilder modelBuilder)
        //{
        //    // 
        //    modelBuilder.Entity<RobotAgent>()
        //        .HasMany(r => r.ApiPermissions)    // 一个机器人有多个权限
        //        .WithMany(a => a.RobotAgents)      // 一个权限属于多个机器人
        //        .UsingEntity(
        //        "BotPermission",               // 告诉 EF Core：在数据库里自动建一张叫 "BotPermission" 的表
        //        l => l.HasOne(typeof(ApiPermission)).WithMany().HasForeignKey("ApiId"),
        //        r => r.HasOne(typeof(RobotAgent)).WithMany().HasForeignKey("BotId")
        //        );
        //}
    }
}
