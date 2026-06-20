using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.AspNetCore.Mvc;

namespace IEIS.IMBotService.HttpApi.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Route("api/im-bot/[controller]")]
    public class TestController: AbpController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetTest")]
        public async Task<string> GetTestAsync()
        {
            return await Task.FromResult("回复");
        }
    }
}
