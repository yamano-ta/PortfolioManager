using System;
using System.Collections.Generic;
using System.Text;

namespace PortfolioManager.Constants
{
    /// <summary>
    /// アカウント関連グリッド定数クラス
    /// </summary>
    internal static class DgvAccountConstants
    {
        public const string Id = "ID";
        public const string CompanyName = "企業名";
        public const string AccountId = "アカウントID";
        public const string DeleteFlag = "ステータス";
        public const string CreatedAt = "作成日時";
        public const string UpdatedAt = "更新日時";
    }

    /// <summary>
    /// ログイン履歴グリッド定数クラス
    /// </summary>
    internal static class DgvLoginLogConstants
    {
        public const string CompanyName = "企業名";
        public const string AccountId = "アカウントID";
        public const string InputAccountId = "画面で入力されたアカウントID";
        public const string Status = "ログインステータス";
        public const string IpAddress = "IPアドレス";
        public const string UserAgent = "ブラウザ・OS情報";
        public const string LoggedAt = "ログイン日時";
    }
}
