using Common.AppSettings;
using Common.Constants;
using DBAccess.DBAccess;
using DBAccess.Dto;
using Loghelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text;
using Dapper;

namespace DBAccess.Dao
{
    public class AccountDao
    {
        /// <summary>
        /// アカウント数取得処理(削除済み含む)
        /// </summary>
        /// <param name="connectionStrings">接続文字列クラス</param>
        /// <param name="loginId">ログインID</param>
        /// <returns>アカウント数</returns>
        public int NotDeletedAccountCount(ConnectionStrings connectionStrings, string loginId)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            StringBuilder sb = new StringBuilder();

            sb.Append("SELECT COUNT(*) AS count \n");
            sb.Append("FROM m_account \n");
            sb.Append("WHERE login_id = @login_id;");

            try
            {
                int accountCount = 0;

                using (MySqlAccess mySqlAccess = new MySqlAccess(connectionStrings.Server, connectionStrings.Database, connectionStrings.UserID, connectionStrings.Password, connectionStrings.Port))
                {
                    mySqlAccess.Open();

                    Dictionary<string, object> paramsList = new Dictionary<string, object>();

                    paramsList.Add("@login_id", loginId);

                    string sql = sb.ToString();

                    DataTable dt = new DataTable();

                    dt = mySqlAccess.Select(sql, paramsList);

                    accountCount = int.Parse(dt.Rows[0]["count"].ToString()!);
                }

                Logger.Information(string.Format(MessageConstants.Info01, "アカウント数取得処理(削除済み含む)"));

                return accountCount;
            }
            catch
            {
                Logger.Error(string.Format(MessageConstants.Err01, "アカウント数取得処理(削除済み含む)"));
                throw;
            }
        }

        /// <summary>
        /// アカウント登録処理
        /// </summary>
        /// <param name="connectionStrings">接続文字列クラス</param>
        /// <param name="companyName">企業名</param>
        /// <param name="accountId">ログインID</param>
        /// <param name="hashedPass">パスワード(ハッシュ化済み)</param>
        /// <param name="dateTimeNow">現在時刻</param>
        public void InsertAccount(ConnectionStrings connectionStrings, string companyName, string loginId, string hashedPass, DateTime dateTimeNow)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            StringBuilder sb = new StringBuilder();

            sb.Append("INSERT INTO m_account (\n");
            sb.Append("    company_name,\n");
            sb.Append("    login_id,\n");
            sb.Append("    password_hash,\n");
            sb.Append("    delete_flag,\n");
            sb.Append("    created_at,\n");
            sb.Append("    updated_at\n");
            sb.Append("    ) \n");
            sb.Append("VALUES (\n");
            sb.Append("    @company_name,\n");
            sb.Append("    @login_id,\n");
            sb.Append("    @password_hash,\n");
            sb.Append("    @delete_flag,\n");
            sb.Append("    @created_at,\n");
            sb.Append("    @updated_at\n");
            sb.Append("    );");

            try
            {
                using (MySqlAccess mySqlAccess = new MySqlAccess(connectionStrings.Server, connectionStrings.Database, connectionStrings.UserID, connectionStrings.Password, connectionStrings.Port))
                {
                    mySqlAccess.Open();

                    Dictionary<string, object> paramsList = new Dictionary<string, object>();

                    if (companyName == "" || companyName == null) paramsList.Add("@company_name", DBNull.Value);
                    else paramsList.Add("@company_name", companyName);
                    paramsList.Add("@login_id", loginId);
                    paramsList.Add("@password_hash", hashedPass);
                    paramsList.Add("@delete_flag", 0);
                    paramsList.Add("@created_at", dateTimeNow);
                    paramsList.Add("@updated_at", dateTimeNow);

                    string sql = sb.ToString();

                    mySqlAccess.Execute(sql, paramsList);
                }

                Logger.Information(string.Format(MessageConstants.Info01, $"アカウント登録処理"));
            }
            catch
            {
                Logger.Error(string.Format(MessageConstants.Err01, "アカウント登録処理"));
                throw;
            }
        }

        /// <summary>
        /// アカウント更新処理
        /// </summary>
        /// <param name="connectionStrings">接続文字列クラス</param>
        /// <param name="companyName">企業名</param>
        /// <param name="accountId">ログインID</param>
        /// <param name="hashedPass">パスワード(ハッシュ化済み)</param>
        /// <param name="dateTimeNow">現在時刻</param>
        public void UpdateAccount(ConnectionStrings connectionStrings, string companyName, string loginId, string hashedPass, DateTime dateTimeNow)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            StringBuilder sb = new StringBuilder();

            sb.Append("UPDATE m_account \n");
            sb.Append("SET company_name = @company_name,\n");
            sb.Append("    password_hash = @password_hash,\n");
            sb.Append("    delete_flag = @delete_flag,\n");
            sb.Append("    updated_at = @updated_at\n");
            sb.Append("WHERE login_id = @login_id;");

            try
            {
                using (MySqlAccess mySqlAccess = new MySqlAccess(connectionStrings.Server, connectionStrings.Database, connectionStrings.UserID, connectionStrings.Password, connectionStrings.Port))
                {
                    Dictionary<string, object> paramsList = new Dictionary<string, object>();

                    if (companyName == "" || companyName == null) paramsList.Add("@company_name", DBNull.Value);
                    else paramsList.Add("@company_name", companyName);
                    paramsList.Add("@password_hash", hashedPass);
                    paramsList.Add("@delete_flag", 0);
                    paramsList.Add("@updated_at", dateTimeNow);
                    paramsList.Add("@login_id", loginId);

                    string sql = sb.ToString();

                    mySqlAccess.Execute(sql, paramsList);
                }

                Logger.Information(string.Format(MessageConstants.Info01, "アカウント更新処理"));
            }
            catch
            {
                Logger.Error(string.Format(MessageConstants.Err01, "アカウント更新処理"));
                throw;
            }
        }

        /// <summary>
        /// 全アカウント取得処理
        /// </summary>
        /// <param name="connectionStrings">接続文字列クラス</param>
        /// <returns>全アカウント情報</returns>
        public List<AccountDto> SelectAllAccount(ConnectionStrings connectionStrings)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            StringBuilder sb = new StringBuilder();

            sb.Append("SELECT id,\n");
            sb.Append("    company_name,\n");
            sb.Append("    login_id,\n");
            sb.Append("    password_hash,\n");
            sb.Append("    delete_flag,\n");
            sb.Append("    created_at,\n");
            sb.Append("    updated_at \n");
            sb.Append("FROM m_account;");

            try
            {
                List<AccountDto> accountDtoList = new List<AccountDto>();

                using (MySqlAccess mySqlAccess = new MySqlAccess(connectionStrings.Server, connectionStrings.Database, connectionStrings.UserID, connectionStrings.Password, connectionStrings.Port))
                {
                    mySqlAccess.Open();

                    string sql = sb.ToString();

                    DataTable dt = new DataTable();

                    dt = mySqlAccess.Select(sql);

                    AccountDto accountDto = new AccountDto();

                    foreach (DataRow dr in dt.Rows)
                    {
                        accountDto = new AccountDto();

                    }

                    var dtr = dt.CreateDataReader();

                    accountDtoList = dtr.Parse<AccountDto>().ToList();
                }

                Logger.Information(string.Format(MessageConstants.Info01, $"全アカウント取得処理にて{accountDtoList.Count}件のアカウント取得"));

                return accountDtoList;
            }
            catch
            {
                Logger.Error(string.Format(MessageConstants.Err01, "全アカウント取得処理"));
                throw;
            }
        }

        /// <summary>
        /// アカウント削除処理
        /// </summary>
        /// <param name="connectionStrings">接続文字列クラス</param>
        /// <param name="dgvAccountDtoList">アカウント削除対象リスト</param>
        /// <param name="dateTimeNow">現在時刻</param>
        public void DeleteAccount(ConnectionStrings connectionStrings, List<DgvAccountDto> dgvAccountDtoList, DateTime dateTimeNow)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            StringBuilder sb = new StringBuilder();

            sb.Append("UPDATE m_account \n");
            sb.Append("SET delete_flag = @delete_flag,\n");
            sb.Append("    updated_at = @updated_at\n");
            sb.Append("WHERE id = @id;");


            using (MySqlAccess mySqlAccess = new MySqlAccess(connectionStrings.Server, connectionStrings.Database, connectionStrings.UserID, connectionStrings.Password, connectionStrings.Port))
            {
                try
                {
                    Dictionary<string, object> paramsList;

                    mySqlAccess.Open();
                    mySqlAccess.BeginTransaction();

                    string sql = sb.ToString();

                    foreach (DgvAccountDto dgvAccountDto in dgvAccountDtoList)
                    {
                        paramsList = new Dictionary<string, object>();

                        paramsList.Add("@delete_flag", 1);
                        paramsList.Add("@updated_at", dateTimeNow);
                        paramsList.Add("@id", dgvAccountDto.id);

                        mySqlAccess.Execute(sql, paramsList);
                    }
                    mySqlAccess.Commit();

                    Logger.Information(string.Format(MessageConstants.Info01, $"アカウント削除処理にて{dgvAccountDtoList.Count}のアカウント削除"));
                }
                catch
                {
                    Logger.Error(string.Format(MessageConstants.Err01, "アカウント削除処理"));

                    try
                    {
                        mySqlAccess.Rollback();
                    }
                    catch
                    {
                        Logger.Error(string.Format(MessageConstants.Err02, "アカウント削除処理"));
                    }

                    throw;
                }
            }

        }
    }
}
