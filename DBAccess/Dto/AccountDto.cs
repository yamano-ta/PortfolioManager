namespace DBAccess.Dto
{
    /// <summary>
    /// アカウントDtoクラス
    /// </summary>
    public class AccountDto
    {
        /// <summary>
        /// ID(連番)
        /// </summary>
        public int id { get; init; }

        /// <summary>
        /// 企業名
        /// </summary>
        public string? company_name { get; init; }

        /// <summary>
        /// ログインID
        /// </summary>
        public string login_id { get; init; } = "";

        /// <summary>
        /// パスワード(ハッシュ化)
        /// </summary>
        public string password_hash { get; init; } = "";

        /// <summary>
        /// Deleteフラグ
        /// </summary>
        public bool delete_flag { get; init; }

        /// <summary>
        /// 作成日時
        /// </summary>
        public DateTime created_at { get; init; }

        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime updated_at { get; init; }
    }

    /// <summary>
    /// アカウント関連グリッド表示用Dtoクラス
    /// </summary>
    public class DgvAccountDto
    {
        /// <summary>
        /// チェックボックス
        /// </summary>
        public bool checkbox { get; init; }

        /// <summary>
        /// ID(連番)
        /// </summary>
        public int id { get; init; }

        /// <summary>
        /// 企業名
        /// </summary>
        public string? company_name { get; init; }

        /// <summary>
        /// ログインID
        /// </summary>
        public string login_id { get; init; } = "";

        /// <summary>
        /// Deleteフラグ
        /// </summary>
        public bool delete_flag { get; init; }

        /// <summary>
        /// 表示用Deleteフラグ
        /// </summary>
        public string txt_delete_flag
        {
            get
            {
                return delete_flag == true ? "削除済み" : "利用中";
            }
        }

        /// <summary>
        /// 作成日時
        /// </summary>
        public DateTime created_at { get; init; }

        /// <summary>
        /// 更新日時
        /// </summary>
        public DateTime updated_at { get; init; }
    }
}
