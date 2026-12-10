using Common.AppSettings;
using DBAccess.Dao;
using DBAccess.Dto;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Loghelper;

namespace PortfolioManager.Services
{
    internal class LoginLogService
    {
        private ConnectionStrings connectionStrings;

        private LoginLogDao loginLogDao;

        internal LoginLogService(ConnectionStrings connectionStrings)
        {
            this.connectionStrings = connectionStrings;
            loginLogDao = new LoginLogDao();
        }

        /// <summary>
        /// ログイン履歴取得処理<br/>
        /// (ログが多くなった場合、取得件数を指定できるように拡張する)
        /// </summary>
        /// <param name="txtViewCount">表示件数</param>
        /// <returns>ログイン履歴グリッド表示用リスト</returns>
        internal List<DgvLoginLogDto> GetLoginLog(string txtViewCount)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            int viewCount = int.Parse(txtViewCount);

            return loginLogDao.SelectLoginLog(connectionStrings, viewCount);
        }
    }
}
