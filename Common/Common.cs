using Common.AppSettings;
using Loghelper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Reflection;
using DotNetEnv;
using System.Runtime.CompilerServices;
using System.Text;

namespace Common
{
    public class Common
    {
        /// <summary>
        /// 接続文字列読み取み処理
        /// </summary>
        /// <returns>接続文字列</returns>
        public static ConnectionStrings ReadConnectionStrings()
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            IConfiguration configuration;

            var envPath = Path.Combine(AppContext.BaseDirectory, ".env");
            if (File.Exists(envPath))
            {
                Env.Load(envPath);
            }

            var env = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
                      ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
                      ?? "Production";

            configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
            .Build();

            string Server = configuration["ConnectionStrings:Server"]!;
            string Database = configuration["ConnectionStrings:Database"]!;
            string UserID = configuration["ConnectionStrings:UserID"]!;
            string Password = configuration["ConnectionStrings:Password"]!;
            string Port = configuration["ConnectionStrings:Port"]!;

            var connectionStrings = new ConnectionStrings {
                Server = Server,
                Database = Database,
                UserID = UserID,
                Password = Password,
                Port = Port
            };

            return connectionStrings;
        }
    }
}
