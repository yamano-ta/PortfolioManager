using System;
using System.Collections.Generic;
using System.Text;

namespace DBAccess.Dto
{
    /// <summary>
    /// ログイン履歴グリッド表示用Dtoクラス
    /// </summary>
    public class DgvLoginLogDto
    {
        /// <summary>
        /// ID(連番)
        /// </summary>
        public int id { get; init; }

        /// <summary>
        /// アカウントマスターテーブルの連番ID
        /// </summary>
        public int account_id { get; init; }

        /// <summary>
        /// 企業名
        /// </summary>
        public string? company_name { get; init; }

        /// <summary>
        /// ログインID
        /// </summary>
        public string login_id { get; init; } = "";

        /// <summary>
        /// ログイン画面で入力されたログインID
        /// </summary>
        public string input_login_id { get; init; } = "";

        /// <summary>
        /// ログインステータス
        /// </summary>
        public bool status { get; init; }

        /// <summary>
        /// 表示用ログインステータス
        /// </summary>
        public string txt_status
        {
            get
            {
                return status == true ? "成功" : "失敗";
            }
        }

        /// <summary>
        /// 接続元IPアドレス
        /// </summary>
        public string ip_address { get; init; } = "";

        /// <summary>
        /// ブラウザ・OS情報
        /// </summary>
        public string user_agent { get; init; } = "";

        /// <summary>
        /// ログイン日時
        /// </summary>
        public DateTime logged_at { get; init; }
    }
}
