namespace Common.Constants
{
    public static class MessageConstants
    {
        // 通常メッセージ
        public const string Info01 = "{0}に成功しました。";
        public const string Info02 = "{0}を登録しました。";
        public const string Info03 = "{0}を更新しました。";
        public const string Info04 = "{0}を削除しました。";

        // 警告メッセージ
        public const string Warn01 = "{0}が入力されていません。";
        public const string Warn02 = "{0}入力してください。";
        public const string Warn03 = "{0}が含まれています。";

        // エラーメッセージ
        public const string Err01 = "に失敗しました。";
        public const string Err02 = "のロールバックに失敗しました。";

        // メッセージボックスタイトル
        public const string MsgBoxInfoTitle = "確認";
        public const string MsgBoxWarnTitle = "警告";
        public const string MsgBoxErrTitle = "エラー";
    }
}
