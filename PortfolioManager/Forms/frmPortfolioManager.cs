using Common.AppSettings;
using Common.Constants;
using DBAccess;
using DBAccess.DBAccess;
using DBAccess.Dto;
using Loghelper;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic.ApplicationServices;
using MySqlConnector;
using PortfolioManager.Services;
using System.ComponentModel;
using System.Linq.Dynamic.Core;
using System.Reflection;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Forms.PortfolioManager
{
    public partial class frmPortfolioManager : Form
    {
        private ConnectionStrings connectionStrings;
        private AccountService accountService;
        private LoginLogService loginLogService;
        private List<AccountDto> allAccountDtoList;
        private List<DgvAccountDto> dgvDeleteAccountDtoList;
        private List<DgvAccountDto> dgvViewAccountDtoList;
        private List<DgvLoginLogDto> dgvLoginLogDtoList;


        public frmPortfolioManager(ConnectionStrings connectionStrings)
        {
            InitializeComponent();

            this.connectionStrings = connectionStrings;
            accountService = new AccountService(connectionStrings);
            allAccountDtoList = new List<AccountDto>();
            loginLogService = new LoginLogService(connectionStrings);
            dgvDeleteAccountDtoList = new List<DgvAccountDto>();
            dgvViewAccountDtoList = new List<DgvAccountDto>();
            dgvLoginLogDtoList = new List<DgvLoginLogDto>();
        }

        /// <summary>
        /// ロード処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void frmPortfolioManager_Load(object sender, EventArgs e)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            // パスワード初期表示
            txtPass.Text = PasswordService.GenerateSecurePassword();

            // 全アカウント情報取得
            allAccountDtoList = accountService.GetAllAccount();

            // アカウント削除グリッド初期表示処理
            dgvDeleteAccountDtoList = DgvService.ViewDgvDeleteAccount(dgvDeleteAccount, allAccountDtoList);
            DgvService.SettingDgvDeleteAccount(dgvDeleteAccount);

            // アカウント一覧グリッド初期表示処理
            dgvViewAccountDtoList = DgvService.ViewDgvViewAccount(dgvViewAccount, allAccountDtoList);
            DgvService.SettingDgvViewAccount(dgvViewAccount);

            // ログイン履歴情報取得
            dgvLoginLogDtoList = loginLogService.GetLoginLog(txtLoginLogViewCount.Text);
            dgvLoginLog.DataSource = dgvLoginLogDtoList;
            DgvService.SettingDgvLoginLog(dgvLoginLog);
        }

        #region ボタン処理
        /// <summary>
        /// アカウント登録ボタン押下時処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnInsertOrUpdate_Click(object sender, EventArgs e)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            // データ登録用日時
            DateTime dateTimeNow = DateTime.Now;

            string companyName = txtCompanyName.Text;
            string accountId = txtAccountId.Text;
            string pass = txtPass.Text;

            // --------------------------------
            // アカウントID・パスワード入力確認
            // --------------------------------

            bool textCheck = true;

            if (accountId == "")
            {
                lblWarningAccountId.Text = string.Format(MessageConstants.Warn01, "アカウントID");
                textCheck = false;
            }
            else if (!accountId.Any(c => char.IsLetter(c))) // 数字・記号以外が含まれている場合
            {
                lblWarningAccountId.Text = string.Format(MessageConstants.Warn02, "一文字以上のアルファベットを");
                textCheck = false;
            }
            else if (lblWarningAccountId.Text != "")
            {
                lblWarningAccountId.Text = "";
            }


            if (pass == "")
            {
                lblWarningPass.Text = string.Format(MessageConstants.Warn01, "パスワード");
                textCheck = false;
            }
            else if (pass.Any(c => char.IsWhiteSpace(c))) // 空白が含まれている場合
            {
                lblWarningPass.Text = string.Format(MessageConstants.Warn03, "空白が");
                textCheck = false;
            }
            else if (pass.Length < 15)
            {
                lblWarningPass.Text = string.Format(MessageConstants.Warn02, "パスワードは15文字以上で"); // パスワードの文字数が足りていない場合
                textCheck = false;
            }
            else if (!pass.Any(c => char.IsUpper(c)) || !pass.Any(c => char.IsLower(c)) || !pass.Any(c => char.IsDigit(c)) || !pass.Any(c => !char.IsLetterOrDigit(c)))
            {
                lblWarningPass.Text = string.Format(MessageConstants.Warn02, "大文字・小文字・数字・記号を各一文字以上"); // 大文字・小文字・数字・記号が各一文字以上入力されていない場合
                textCheck = false;
            }
            else if (lblWarningPass.Text != "")
            {
                lblWarningPass.Text = "";
            }

            if (!textCheck)
            {
                return;
            }

            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // ------------------
                // アカウント存在確認
                // ------------------

                bool accountCheck = accountService.AccountExists(accountId);

                // --------------------
                // パスワードハッシュ化
                // --------------------

                string hashedPass = accountService.HashingPass(pass);


                // アカウントが存在している場合
                if (accountCheck)
                {
                    DialogResult result = MessageBox.Show("同じアカウントIDで既に登録されています。\n企業名・パスワードの情報を更新しますか？\n※削除済みのアカウントIDの場合はアカウントが復元します。", MessageConstants.MsgBoxInfoTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (result == DialogResult.Yes)
                    {
                        accountService.RegisterAccount(1, companyName, accountId, hashedPass, dateTimeNow);
                        MessageBox.Show(string.Format(MessageConstants.Info03, "アカウントの情報"), MessageConstants.MsgBoxInfoTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    accountService.RegisterAccount(0, companyName, accountId, hashedPass, dateTimeNow);
                    MessageBox.Show(string.Format(MessageConstants.Info02, "アカウント"), MessageConstants.MsgBoxInfoTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // ----------------
                // 画面表示更新処理
                // ----------------

                // 全アカウント情報取得
                allAccountDtoList = accountService.GetAllAccount();

                // アカウント削除グリッド表示更新
                dgvDeleteAccountDtoList = DgvService.ViewDgvDeleteAccount(dgvDeleteAccount, allAccountDtoList);

                // アカウント一覧グリッド表示更新
                dgvViewAccountDtoList = DgvService.ViewDgvViewAccount(dgvViewAccount, allAccountDtoList);

                // アカウント削除グリッド表示初期化
                DgvService.DefaultChangeDgv(dgvDeleteAccount, dgvDeleteAccountDtoList, "dgvDeleteAccount", false);

                // アカウント一覧グリッド表示初期化
                DgvService.DefaultChangeDgv(dgvViewAccount, dgvViewAccountDtoList, "dgvViewAccount", false);
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                MessageBox.Show(ex.Message, MessageConstants.MsgBoxErrTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        /// <summary>
        /// パスワード変更ボタン押下時処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnChangePass_Click(object sender, EventArgs e)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            txtPass.Text = PasswordService.GenerateSecurePassword();
        }

        /// <summary>
        /// アカウント削除ボタン押下時処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            // データ登録用日時
            DateTime dateTimeNow = DateTime.Now;

            // アカウント削除グリッド(dgvDeleteAccount)がNullの場合
            if (dgvDeleteAccount.DataSource == null)
            {
                return;
            }

            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // --------------------------
                // アカウント削除選択状況確認
                // --------------------------
                dgvDeleteAccountDtoList = (List<DgvAccountDto>)dgvDeleteAccount.DataSource!;

                List<DgvAccountDto> checkedDeleteAccountDtoList = dgvDeleteAccountDtoList.Where(d => d.checkbox).ToList();
                int deleteAccountCount = checkedDeleteAccountDtoList.Count;

                DialogResult result = MessageBox.Show($"選択されている{deleteAccountCount.ToString()}個を削除してよろしいですか？", MessageConstants.MsgBoxInfoTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    accountService.DeleteAccount(checkedDeleteAccountDtoList, dateTimeNow);

                    MessageBox.Show(string.Format(MessageConstants.Info03, $"{deleteAccountCount.ToString()}個のアカウントを削除しました。"), MessageConstants.MsgBoxInfoTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    return;
                }

                // ----------------
                // 画面表示更新処理
                // ----------------

                // 全アカウント情報取得
                allAccountDtoList = accountService.GetAllAccount();

                // アカウント削除グリッド表示更新
                dgvDeleteAccountDtoList = DgvService.ViewDgvDeleteAccount(dgvDeleteAccount, allAccountDtoList);

                // アカウント一覧グリッド表示更新
                dgvViewAccountDtoList = DgvService.ViewDgvViewAccount(dgvViewAccount, allAccountDtoList);

                // アカウント削除グリッド表示初期化
                DgvService.DefaultChangeDgv(dgvDeleteAccount, dgvDeleteAccountDtoList, "dgvDeleteAccount", false);

                // アカウント一覧グリッド表示初期化
                DgvService.DefaultChangeDgv(dgvViewAccount, dgvViewAccountDtoList, "dgvViewAccount", false);

            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                MessageBox.Show(ex.Message, MessageConstants.MsgBoxErrTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        /// <summary>
        /// アカウント削除一覧更新ボタン押下時処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUpdateDeleteAccount_Click(object sender, EventArgs e)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // 全アカウント情報取得
                allAccountDtoList = accountService.GetAllAccount();

                // アカウント削除グリッド表示更新
                dgvDeleteAccountDtoList = DgvService.ViewDgvDeleteAccount(dgvDeleteAccount, allAccountDtoList);

                // アカウント削除グリッド初期化
                DgvService.DefaultChangeDgv(dgvDeleteAccount, dgvDeleteAccountDtoList, "dgvDeleteAccount", false);
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                MessageBox.Show(ex.Message, MessageConstants.MsgBoxErrTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        /// <summary>
        /// アカウント一覧更新ボタン押下時処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUpdateViewAccount_Click(object sender, EventArgs e)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // 全アカウント情報取得
                allAccountDtoList = accountService.GetAllAccount();

                // アカウント一覧グリッド表示更新
                dgvViewAccountDtoList = DgvService.ViewDgvViewAccount(dgvViewAccount, allAccountDtoList);

                // アカウント一覧グリッド初期化
                DgvService.DefaultChangeDgv(dgvViewAccount, dgvViewAccountDtoList, "dgvViewAccount", false);
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                MessageBox.Show(ex.Message, MessageConstants.MsgBoxErrTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        /// <summary>
        /// ログイン履歴一覧更新ボタン押下時処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUpdateLoginLog_Click(object sender, EventArgs e)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // ログイン履歴情報取得
                dgvLoginLogDtoList = loginLogService.GetLoginLog(txtLoginLogViewCount.Text);

                // ログイン履歴グリッド表示更新
                dgvLoginLog.DataSource = dgvLoginLogDtoList;

                // ログイン履歴グリッド初期化
                DgvService.DefaultChangeDgv(dgvLoginLog, dgvLoginLogDtoList, "dgvLoginLog", false);
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message);
                MessageBox.Show(ex.Message, MessageConstants.MsgBoxErrTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }
        #endregion

        #region DGVカラムヘッダー処理
        /// <summary>
        /// アカウント削除一覧カラム押下時処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvDeleteAccount_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            int clickedColumnIndex = e.ColumnIndex;

            // チェックボックス列のヘッダーを押下した場合
            if (clickedColumnIndex == 0)
            {
                return;
            }

            Cursor.Current = Cursors.WaitCursor;

            DgvService.SortDgv(dgvDeleteAccount, dgvDeleteAccountDtoList, clickedColumnIndex, "dgvDeleteAccount");

            Cursor.Current = Cursors.Default;
        }

        /// <summary>
        /// アカウント一覧カラム押下時処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvViewAccount_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            int clickedColumnIndex = e.ColumnIndex;

            Cursor.Current = Cursors.WaitCursor;

            DgvService.SortDgv(dgvViewAccount, dgvViewAccountDtoList, clickedColumnIndex, "dgvViewAccount");

            Cursor.Current = Cursors.WaitCursor;
        }

        /// <summary>
        /// ログイン履歴カラム押下処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvLoginLog_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            int clickedColumnIndex = e.ColumnIndex;

            Cursor.Current = Cursors.WaitCursor;

            DgvService.SortDgv(dgvLoginLog, dgvLoginLogDtoList, clickedColumnIndex, "dgvLoginLog");

            Cursor.Current = Cursors.WaitCursor;
        }

        #endregion

        #region その他処理

        /// <summary>
        /// ログイン履歴グリッド表示件数テキストボックス入力時処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtLoginLogViewCount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            if (txtLoginLogViewCount.Text == "0")
            {
                txtLoginLogViewCount.Text = "";
            }

        }

        /// <summary>
        /// ログイン履歴グリッド表示件数テキストボックスフォーカス移動時処理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtLoginLogViewCount_Leave(object sender, EventArgs e)
        {
            if (txtLoginLogViewCount.Text == "")
            {
                txtLoginLogViewCount.Text = "1";
            }
        }
        #endregion
    }
}
