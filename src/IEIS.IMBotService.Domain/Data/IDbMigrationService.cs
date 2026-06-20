using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Domain.Data
{
    public interface IDbMigrationService
    {
        /// <summary>
        /// Migrate
        /// </summary>
        /// <returns></returns>
        Task MigrateAsync();
    }
}
