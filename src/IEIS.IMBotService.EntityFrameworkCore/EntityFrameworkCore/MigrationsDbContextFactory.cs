using IEIS.IMBotService.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace IEIS.IMBotService.EntityFrameworkCore;

public class MigrationsDbContextFactory : IDesignTimeDbContextFactory<IMBotServiceDbContext>
{
    public IMBotServiceDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        var builder = new DbContextOptionsBuilder<IMBotServiceDbContext>()
            .UseNpgsql(configuration.GetConnectionString(IMBotServiceConsts.ConnectionStringName));

        return new IMBotServiceDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.Development.json", optional: false);

        return builder.Build();
    }
}
