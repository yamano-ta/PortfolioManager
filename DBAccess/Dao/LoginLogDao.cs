using Common.AppSettings;
using Common.Constants;
using Dapper;
using DBAccess.DBAccess;
using DBAccess.Dto;
using Loghelper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text;

namespace DBAccess.Dao
{
    public class LoginLogDao
    {
        /// <summary>
        /// ログイン履歴取得処理
        /// </summary>
        /// <param name="connectionStrings">接続文字列クラス</param>
        /// <param name="selectCount">取得件数</param>
        /// <returns>ログイン履歴グリッド表示用リスト</returns>
        public List<DgvLoginLogDto> SelectLoginLog(ConnectionStrings connectionStrings, int selectCount)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            StringBuilder sb = new StringBuilder();

            sb.Append("SELECT l.id,\n");
            sb.Append("    l.account_id,\n");
            sb.Append("    a.company_name,\n");
            sb.Append("    a.login_id,\n");
            sb.Append("    l.input_login_id,\n");
            sb.Append("    l.status,\n");
            sb.Append("    l.ip_address,\n");
            sb.Append("    l.user_agent, \n");
            sb.Append("    l.logged_at \n");
            sb.Append("FROM t_login_log AS l \n");
            sb.Append("INNER JOIN m_account AS a \n");
            sb.Append("ON l.account_id = a.id  \n");
            sb.Append("ORDER BY l.id DESC \n");
            sb.Append($"LIMIT {selectCount.ToString()};");

            try
            {
                List<DgvLoginLogDto> loginLogDtoList = new List<DgvLoginLogDto>();

                using (MySqlAccess mySqlAccess = new MySqlAccess(connectionStrings.Server, connectionStrings.Database, connectionStrings.UserID, connectionStrings.Password, connectionStrings.Port))
                {
                    mySqlAccess.Open();

                    string sql = sb.ToString();

                    DataTable dt = new DataTable();

                    dt = mySqlAccess.Select(sql);

                    DgvLoginLogDto dgvLoginLogDto = new DgvLoginLogDto();

                    foreach (DataRow dr in dt.Rows)
                    {
                        dgvLoginLogDto = new DgvLoginLogDto();

                    }

                    var dtr = dt.CreateDataReader();

                    loginLogDtoList = dtr.Parse<DgvLoginLogDto>().ToList();
                }

                Logger.Information(string.Format(MessageConstants.Info01, $"ログイン履歴取得処理にて{loginLogDtoList.Count}件のログイン履歴取得"));

                return loginLogDtoList;
            }
            catch
            {
                Logger.Error(string.Format(MessageConstants.Err01, "全アカウント取得処理"));
                throw;
            }
        }
    }
}
