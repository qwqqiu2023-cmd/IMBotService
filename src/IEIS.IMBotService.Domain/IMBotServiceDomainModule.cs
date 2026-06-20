using IEIS.IMBotService.Domain.Shared;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace IEIS.IMBotService.Domain
{
    [DependsOn(
        typeof(IMBotServiceDomainSharedModule),
        typeof(AbpDddDomainModule)
    )]
    public class IMBotServiceDomainModule: AbpModule
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
        }
    }
}
