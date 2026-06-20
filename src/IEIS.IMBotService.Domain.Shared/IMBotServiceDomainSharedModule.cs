using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Domain;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace IEIS.IMBotService.Domain.Shared
{
    [DependsOn(
        typeof(AbpDddDomainSharedModule)
    )]
    public class IMBotServiceDomainSharedModule: AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            Configure<AbpVirtualFileSystemOptions>(options =>
            {
                options.FileSets.AddEmbedded<IMBotServiceDomainSharedModule>();
            });
        }
    }
}
