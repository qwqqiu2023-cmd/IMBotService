using IEIS.IMBotService.Application.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Http;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

namespace IEIS.IMBotService.HttpApi
{
    /// <summary>
    /// 
    /// </summary>
    [DependsOn(
        typeof(IMBotServiceApplicationContractsModule),
        typeof(AbpAspNetCoreMvcModule),
        typeof(AbpHttpModule)
    )]
    public class IMBotServiceHttpApiModule: AbpModule
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            ConfigureLocalization();
        }

        private void ConfigureLocalization()
        {
            
        }
    }
}
