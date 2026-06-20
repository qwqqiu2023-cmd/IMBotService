using IEIS.IMBotService.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.ObjectExtending;

namespace IEIS.IMBotService.Application.Contracts
{
    [DependsOn(
        typeof(IMBotServiceDomainSharedModule),
        typeof(AbpDddApplicationContractsModule),
        typeof(AbpObjectExtendingModule)
    )]
    public class IMBotServiceApplicationContractsModule: AbpModule
    {
        public override void PreConfigureServices(ServiceConfigurationContext context)
        {
            IMBotServiceDtoExtensions.Configure();
        }
    }
}
