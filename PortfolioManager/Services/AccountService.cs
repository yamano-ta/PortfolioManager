using Common.AppSettings;
using DBAccess.Dao;
using DBAccess.Dto;
using Loghelper;
using Microsoft.AspNetCore.Identity;
using PortfolioManager.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using System.Linq.Dynamic.Core;

namespace PortfolioManager.Services
{
    internal class AccountService
    {
        private ConnectionStrings connectionStrings;
        private AccountDao accountDao;

        internal AccountService(ConnectionStrings connectionStrings)
        {
            this.connectionStrings = connectionStrings;
            accountDao = new AccountDao();
        }

        /// <summary>
        /// アカウント存在確認処理
        /// </summary>
        /// <param name="loginId">ログインID(アカウントID)</param>
        /// <returns>アカウントの有無</returns>
        internal bool AccountExists(string loginId)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");
            int accountCount = 0;

            accountCount = accountDao.NotDeletedAccountCount(connectionStrings, loginId);

            return accountCount > 0;
        }

        /// <summary>
        /// パスワードハッシュ化処理
        /// </summary>
        /// <param name="pass">パスワード</param>
        /// <returns>ハッシュ化されたパスワード</returns>
        internal string HashingPass(string pass)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            // PasswordHasher(V3)クラスでパスワードハッシュ化
            var hasher = new PasswordHasher<object>();

            string hashedPass = hasher.HashPassword(null!, pass);

            return hashedPass;
        }

        /// <summary>
        /// アカウント登録・更新処理
        /// </summary>
        /// <param name="registerType">登録タイプ<br/>0：登録<br/>1：更新</param>
        /// <param name="companyName">企業名</param>
        /// <param name="accountId">アカウントID</param>
        /// <param name="hashedPass">パスワード(ハッシュ化済み)</param>
        /// <param name="dateTimeNow">現在時刻</param>
        internal void RegisterAccount(int registerType, string companyName, string accountId, string hashedPass, DateTime dateTimeNow)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            switch (registerType)
            {
                case 0:
                    accountDao.InsertAccount(connectionStrings, companyName, accountId, hashedPass, dateTimeNow);
                    break;
                case 1:
                    accountDao.UpdateAccount(connectionStrings, companyName, accountId, hashedPass, dateTimeNow);
                    break;
                default:
                    throw new Exception("ソース状で範囲外の登録タイプが設定されています。");
            }
        }

        /// <summary>
        /// 全アカウント取得処理
        /// </summary>
        /// <returns>全アカウント情報</returns>
        internal List<AccountDto> GetAllAccount()
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            return accountDao.SelectAllAccount(connectionStrings);
        }

        /// <summary>
        /// アカウント削除処理
        /// </summary>
        /// <param name="dgvAccountDtoList">アカウント削除対象リスト</param>
        /// <param name="dateTimeNow">現在時刻</param>
        internal void DeleteAccount(List<DgvAccountDto> dgvAccountDtoList, DateTime dateTimeNow)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            accountDao.DeleteAccount(connectionStrings, dgvAccountDtoList, dateTimeNow);
        }
    }
}
