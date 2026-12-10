using System;
using Serilog;

namespace Loghelper
{
    public static class Logger
    {
        /// <summary>
        /// 初期設定処理
        /// </summary>
        public static void Init()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.File(
                    path: "Log/.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u4}] {Message:lj}{NewLine}{Exception}"
                )
                .CreateLogger();
        }

        /// <summary>
        /// ログレベル：Debug
        /// </summary>
        /// <param name="message">メッセージ</param>
        public static void Debug(string message)
        {
            Log.Debug(message);
        }

        /// <summary>
        /// ログレベル：Information
        /// </summary>
        /// <param name="message">メッセージ</param>
        public static void Information(string message)
        {
            Log.Information(message);
        }

        /// <summary>
        /// ログレベル：Warning
        /// </summary>
        /// <param name="message">メッセージ</param>
        public static void Warning(string message)
        {
            Log.Warning(message);
        }

        /// <summary>
        /// ログレベル：Error
        /// </summary>
        /// <param name="message">メッセージ</param>
        /// <param name="ex">エラー内容</param>
        public static void Error(string message, Exception? ex = null)
        {
            if (ex == null)
            {
                Log.Error(message);
            }
            else
            {
                Log.Error(ex, message);
            }
        }

        /// <summary>
        /// ログレベル：Fatal
        /// </summary>
        /// <param name="message">メッセージ</param>
        /// <param name="ex">エラー内容</param>
        public static void Fatal(string message, Exception? ex = null)
        {
            if (ex == null)
            {
                Log.Fatal(message);
            }
            else
            {
                Log.Fatal(ex, message);
            }
        }

        /// <summary>
        /// アプリ終了時処理
        /// </summary>
        public static void CloseAndFlush()
        {
            Log.CloseAndFlush();
        }
    }
}
