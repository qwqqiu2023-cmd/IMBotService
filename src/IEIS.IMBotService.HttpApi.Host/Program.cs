using Configure.Sdk;
using IEIS.IMBotService.HttpApi.Host;
using Serilog;
#if RELEASE
using System.Net;
#endif

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);

var builder = WebApplication.CreateBuilder(args);
builder.Services.ReplaceConfiguration(builder.Configuration);
builder.Host.AddAppSettingsSecretsJson()
    .UseAutofac().UseConfigure()
    .UseSerilog((ctx, lc) => lc.WriteTo.Console().ReadFrom.Configuration(ctx.Configuration));


#if RELEASE
    builder.WebHost.ConfigureKestrel((context, serverOptions) =>
    {
        serverOptions.Listen(IPAddress.Any, 80);
    });
#endif

//builder.Host.UseAutofac();
await builder.AddApplicationAsync<IMBotServiceHttpApiHostModule>();
var app = builder.Build();
await app.InitializeApplicationAsync();
await app.RunAsync();