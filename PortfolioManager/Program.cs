namespace PortfolioManager
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            Loghelper.Logger.Init();

            try
            {
                Loghelper.Logger.Information("アプリケーションが起動しました。");

                // jsonファイル 接続文字列読み込み処理
                Common.AppSettings.ConnectionStrings connectionStrings = Common.Common.ReadConnectionStrings();

                ApplicationConfiguration.Initialize();
                Application.Run(new Forms.PortfolioManager.frmPortfolioManager(connectionStrings));

                Loghelper.Logger.Information("アプリケーションが正常に終了しました。");
            }
            catch (Exception ex)
            {
                Loghelper.Logger.Fatal("アプリケーションが異常終了しました。", ex);
            }
            finally
            {
                // 3. アプリが閉じるときに、必ずここを通ってログを安全に保存する
                Loghelper.Logger.CloseAndFlush();
            }
        }
    }
}