using IdentityModel.AspNetCore.AccessTokenValidation;
using IEIS.Abp.AspNetCore.MultiTenancy;
using IEIS.IMBotService.Application;
using IEIS.IMBotService.EntityFrameworkCore;
using IEIS.IMBotService.HttpApi.Host.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.OpenApi;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Text;
using Volo.Abp;
using Volo.Abp.AspNetCore;
using Volo.Abp.AspNetCore.MultiTenancy;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc.ExceptionHandling;
using Volo.Abp.AspNetCore.Serilog;
using Volo.Abp.Authorization;
using Volo.Abp.Autofac;
using Volo.Abp.Caching;
using Volo.Abp.Caching.StackExchangeRedis;
using Volo.Abp.DistributedLocking;
using Volo.Abp.Features;
using Volo.Abp.Http;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.ObjectExtending;
using Volo.Abp.Swashbuckle;
using Volo.Abp.Timing;
using Volo.Abp.Validation;

namespace IEIS.IMBotService.HttpApi.Host
{
    /// <summary>
    /// 
    /// </summary>
    [DependsOn(
        typeof(AbpHttpModule),
        typeof(AbpAspNetCoreMvcModule),
        typeof(AbpMultiTenancyModule),
        typeof(AbpAspNetCoreMultiTenancyModule),
        typeof(IEISAspNetCoreMultiTenancyModule),
        typeof(AbpCachingStackExchangeRedisModule),
        typeof(AbpCachingModule),
        typeof(AbpObjectExtendingModule),
        typeof(AbpValidationModule),
        typeof(AbpFeaturesModule),
        typeof(AbpAuthorizationModule),
        typeof(AbpLocalizationModule),
        typeof(AbpAspNetCoreModule),
        typeof(AbpAspNetCoreSerilogModule),
        typeof(IMBotServiceHttpApiModule),
        typeof(AbpSwashbuckleModule),
        typeof(AbpDistributedLockingModule),
        typeof(IMBotServiceApplicationModule)
    )]
    public class IMBotServiceHttpApiHostModule: AbpModule
    {
        /// <summary>
        /// 配置
        /// </summary>
        /// <param name="context"></param>
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            base.ConfigureServices(context);
            context.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "keys")));
            context.Services.AddHealthChecks();  //健康检查            
            context.Services.AddEndpointsApiExplorer();
            context.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
            }).AddNewtonsoftJson(optins =>
            {
                optins.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
                optins.SerializerSettings.ContractResolver = new DefaultContractResolver();
            });

            var configuration = context.Services.GetConfiguration();
            ConfigureAuthentication(context, configuration);
            ConfigureConventionalControllers();
            ConfigureCors(context);
            ConfigureSwaggerServices(context, configuration);
            Configure<MvcOptions>(mvcOptions =>
            {
                mvcOptions.Filters.AddService(typeof(ResponseFilter));
                var abpExceptionFilter = new ServiceFilterAttribute(typeof(AbpExceptionFilter));
                mvcOptions.Filters.Remove(abpExceptionFilter);
                mvcOptions.Filters.AddService(typeof(ExceptionFilter));
            });
            Configure<AbpClockOptions>(options =>
            {
                options.Kind = DateTimeKind.Local;
            });
            context.Services.Configure<FormOptions>(x =>
            {
                x.MultipartBodyLengthLimit = 2097152; // 设置multipart体长度限制
            });
        }
        private static void ConfigureAuthentication(ServiceConfigurationContext context, IConfiguration configuration)
        {
            string authority = configuration["Ids4:Authority"].ToString();
            string apiName = configuration["Ids4:ApiResource"].ToString();
            string apiSecret = configuration["Ids4:ApiResourceSecret"].ToString();
            bool httpsRequired = bool.Parse(configuration["Ids4:HttpsRequired"]);

            context.Services.AddAuthentication(options => {
                options.DefaultScheme = "token";
            })
            // JWT tokens
            .AddJwtBearer("token", options =>
            {
                options.Authority = authority;
                options.Audience = apiName;
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var auth = context.Request.Headers["Authorization"].ToString();

                        if (!string.IsNullOrEmpty(auth) && auth.StartsWith("Bearer "))
                        {
                            var token = auth.Substring("Bearer ".Length);

                            // 👉 快速判断是不是你自己的 Bot Token
                            // 方法1：解码 header 判断 alg=HS256
                            var parts = token.Split('.');
                            if (parts.Length == 3)
                            {
                                try
                                {
                                    var headerJson = Encoding.UTF8.GetString(
                                        Convert.FromBase64String(PadBase64(parts[0]))
                                    );

                                    if (headerJson.Contains("\"alg\":\"HS256\""))
                                    {
                                        // 👉 这是 Bot Token，不归你这个 scheme 处理
                                        context.NoResult();
                                        return Task.CompletedTask;
                                    }
                                }
                                catch { }
                            }
                        }

                        return Task.CompletedTask;
                    }
                };
                options.TokenValidationParameters.ValidTypes = new[] { "at+jwt" };

                // if token does not contain a dot, it is a reference token
                options.ForwardDefaultSelector = Selector.ForwardReferenceToken("introspection");

                if (!httpsRequired) options.RequireHttpsMetadata = false;
            })
            // reference tokens
            .AddOAuth2Introspection("introspection", options =>
            {
                options.Authority = authority;
                options.ClientId = apiName;
                options.ClientSecret = apiSecret;
                options.EnableCaching = true;
                options.CacheDuration = TimeSpan.FromMinutes(5);//default 5 minute
                options.CacheKeyGenerator = (options, token) =>
                {
                    string hashedToken = $"{token}:reference_token".ToSha256();
                    return string.Format(Model.SecurityConst.USER_TOKEN_OUTCOME, hashedToken);
                };

                if (!httpsRequired) options.DiscoveryPolicy.RequireHttps = false;

            });
        }
        private static string PadBase64(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: return base64 + "==";
                case 3: return base64 + "=";
                default: return base64;
            }
        }
        private static void ConfigureCors(ServiceConfigurationContext context)
        {
            context.Services.AddCors(options =>
            {
                options.AddPolicy("im-bot", builder =>
                {
                    builder
                        .AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        ;
                });
            });
        }
        private static void ConfigureSwaggerServices(ServiceConfigurationContext context, IConfiguration configuration)
        {
            context.Services.AddSwaggerGen(
                options =>
                {
                    options.SwaggerDoc("im-bot", new OpenApiInfo { Title = "IMBotService API", Version = "v1.0.1" });
                    //options.DocInclusionPredicate((docName, description) => true);

                    var openApiSecurityScheme = new OpenApiSecurityScheme
                    {
                        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                        Name = "Authorization", //Jwt default param name
                        In = ParameterLocation.Header, //Jwt store address
                        Type = SecuritySchemeType.ApiKey //Security scheme type
                    };
                    options.AddSecurityDefinition("Bearer", openApiSecurityScheme);
                    options.AddSecurityRequirement(doc =>
                    {
                        var requirement = new OpenApiSecurityRequirement();

                        // 通过 doc.SecuritySchemes 引用已定义的 "Bearer" 方案
                        requirement.Add(new OpenApiSecuritySchemeReference("Bearer", doc), Array.Empty<string>().ToList());

                        return requirement;
                    });
                    // Set the comments path for the Swagger JSON and UI.
                    foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        var xmlFile = $"{assembly.GetName().Name}.xml";
                        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                        if (File.Exists(xmlPath))
                        {
                            options.IncludeXmlComments(xmlPath);
                        }
                    }
                });
        }
        private void ConfigureConventionalControllers()
        {
            Configure<AbpAspNetCoreMvcOptions>(options =>
            {
                options.ConventionalControllers.Create(typeof(IMBotServiceHttpApiModule).Assembly);
            });
        }
        /// <summary>
        /// 启动初始化
        /// </summary>
        /// <param name="context"></param>
        public override void OnApplicationInitialization(ApplicationInitializationContext context)
        {
            var configuration = context.GetConfiguration();
            var app = context.GetApplicationBuilder();
            var env = context.GetEnvironment();

            //app.UseRespTimeLog();
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseCorrelationId();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseCors("im-bot");
            app.UseAuthentication();
            app.UseAbpRequestLocalization();
            app.UseAuthorization();
            // 启用 Session 中间件
            //app.UseSession();
            app.UseMultiTenancy();

            app.UseSwagger(options =>
            {
                // 新版本写法：指定输出版本为 OpenAPI 2.0 (即 Swagger 2.0)
                options.OpenApiVersion = OpenApiSpecVersion.OpenApi2_0;
            });
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint($"im-bot/swagger.json", "IMBotServic API");
            });
            app.UseAuditing();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHealthChecks("/health");
            });

            app.UseConfiguredEndpoints();
            
        }
        /// <summary>
        /// 退出时处理
        /// </summary>
        /// <param name="context"></param>
        public override void OnApplicationShutdown(ApplicationShutdownContext context)
        {
        }
    }
}
