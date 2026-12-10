using DBAccess.Dto;
using PortfolioManager.Constants;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Loghelper;
using System.Linq.Dynamic.Core;

namespace PortfolioManager.Services
{
    internal class DgvService
    {
        /// <summary>
        /// アカウント削除グリッドデータソース代入処理
        /// </summary>
        /// <param name="dgv">アカウント削除グリッド</param>
        /// <param name="AccountDtoList">アカウント情報リスト</param>
        /// <returns>アカウント削除グリッド表示用リスト</returns>
        internal static List<DgvAccountDto> ViewDgvDeleteAccount(DataGridView dgv, List<AccountDto> accountDtoList)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            // 削除フラグが立っていないデータのみに絞り、表示カラムなどを抽出
            var dgvaccountDtoList = accountDtoList.Where(a => a.delete_flag != true)
                .Select(a => new DgvAccountDto
                {
                    checkbox = false,
                    id = a.id,
                    company_name = a.company_name,
                    login_id = a.login_id,
                    created_at = a.created_at,
                    updated_at = a.updated_at
                }).ToList();
            dgvaccountDtoList = dgvaccountDtoList.AsQueryable().OrderBy("id").ToList();
            dgv.DataSource = dgvaccountDtoList;

            return dgvaccountDtoList;
        }

        /// <summary>
        /// アカウント削除グリッド表示設定処理
        /// </summary>
        /// <param name="dgv">アカウント削除グリッド</param>
        internal static void SettingDgvDeleteAccount(DataGridView dgv)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            // コピー設定
            dgv.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            // カラムサイズ設定
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.AllowUserToResizeColumns = true;

            // カラム各種設定
            if (dgv.Columns["checkbox"] != null)
            {
                dgv.Columns["checkbox"]!.HeaderText = "";
                dgv.Columns["checkbox"]!.DisplayIndex = 0;
                dgv.Columns["checkbox"]!.Width = 22;
            }
            if (dgv.Columns["id"] != null)
            {
                dgv.Columns["id"]!.Visible = false;
            }
            if (dgv.Columns["company_name"] != null)
            {
                dgv.Columns["company_name"]!.HeaderText = DgvAccountConstants.CompanyName;
                dgv.Columns["company_name"]!.DisplayIndex = 1;
                dgv.Columns["company_name"]!.ReadOnly = true;
                dgv.Columns["company_name"]!.Width = 145;
            }
            if (dgv.Columns["login_id"] != null)
            {
                dgv.Columns["login_id"]!.HeaderText = DgvAccountConstants.AccountId;
                dgv.Columns["login_id"]!.DisplayIndex = 2;
                dgv.Columns["login_id"]!.ReadOnly = true;
                dgv.Columns["login_id"]!.Width = 145;
            }
            if (dgv.Columns["delete_flag"] != null)
            {
                dgv.Columns["delete_flag"]!.Visible = false;
            }
            if (dgv.Columns["txt_delete_flag"] != null)
            {
                dgv.Columns["txt_delete_flag"]!.Visible = false;
            }
            if (dgv.Columns["created_at"] != null)
            {
                dgv.Columns["created_at"]!.HeaderText = DgvAccountConstants.CreatedAt;
                dgv.Columns["created_at"]!.DisplayIndex = 3;
                dgv.Columns["created_at"]!.ReadOnly = true;
                dgv.Columns["created_at"]!.Width = 141;
                dgv.Columns["created_at"]!.DefaultCellStyle.Format = "yyyy/MM/dd HH:mm:ss";
            }
            if (dgv.Columns["updated_at"] != null)
            {
                dgv.Columns["updated_at"]!.HeaderText = DgvAccountConstants.UpdatedAt;
                dgv.Columns["updated_at"]!.DisplayIndex = 4;
                dgv.Columns["updated_at"]!.ReadOnly = true;
                dgv.Columns["updated_at"]!.Width = 141;
                dgv.Columns["updated_at"]!.DefaultCellStyle.Format = "yyyy/MM/dd HH:mm:ss";
            }

            // 新規追加行設定
            dgv.AllowUserToAddRows = false;

            // 行ヘッダー表示設定
            dgv.RowHeadersVisible = false;
        }

        /// <summary>
        /// アカウント一覧グリッドデータソース代入処理
        /// </summary>
        /// <param name="dgv">アカウント一覧グリッド</param>
        /// <param name="AccountDtoList">アカウント情報リスト</param>
        /// <returns>アカウント一覧グリッド表示用リスト</returns>
        internal static List<DgvAccountDto> ViewDgvViewAccount(DataGridView dgv, List<AccountDto> accountDtoList)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            // 表示カラムなどを抽出
            var dgvaccountDtoList = accountDtoList.Select(a => new DgvAccountDto
            {
                checkbox = false,
                id = a.id,
                company_name = a.company_name,
                login_id = a.login_id,
                delete_flag = a.delete_flag,
                created_at = a.created_at,
                updated_at = a.updated_at
            }).ToList();
            dgvaccountDtoList = dgvaccountDtoList.AsQueryable().OrderBy("id").ToList();
            dgv.DataSource = dgvaccountDtoList;

            return dgvaccountDtoList;
        }

        /// <summary>
        /// アカウント削除グリッド表示設定処理
        /// </summary>
        /// <param name="dgv">アカウント削除グリッド</param>
        internal static void SettingDgvViewAccount(DataGridView dgv)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            // コピー設定
            dgv.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            // カラムサイズ設定
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AllowUserToResizeColumns = true;

            // カラム各種設定
            if (dgv.Columns["checkbox"] != null)
            {
                dgv.Columns["checkbox"]!.Visible = false;
            }
            if (dgv.Columns["id"] != null)
            {
                dgv.Columns["id"]!.HeaderText = DgvAccountConstants.Id;
                dgv.Columns["id"]!.DisplayIndex = 0;
                dgv.Columns["id"]!.ReadOnly = true;
                dgv.Columns["id"]!.FillWeight = 20;
            }
            if (dgv.Columns["company_name"] != null)
            {
                dgv.Columns["company_name"]!.HeaderText = DgvAccountConstants.CompanyName;
                dgv.Columns["company_name"]!.DisplayIndex = 1;
                dgv.Columns["company_name"]!.ReadOnly = true;
            }
            if (dgv.Columns["login_id"] != null)
            {
                dgv.Columns["login_id"]!.HeaderText = DgvAccountConstants.AccountId;
                dgv.Columns["login_id"]!.DisplayIndex = 2;
                dgv.Columns["login_id"]!.ReadOnly = true;
            }
            if (dgv.Columns["delete_flag"] != null)
            {
                dgv.Columns["delete_flag"]!.Visible = false;
            }
            if (dgv.Columns["txt_delete_flag"] != null)
            {
                dgv.Columns["txt_delete_flag"]!.HeaderText = DgvAccountConstants.DeleteFlag;
                dgv.Columns["txt_delete_flag"]!.DisplayIndex = 3;
                dgv.Columns["txt_delete_flag"]!.ReadOnly = true;
                dgv.Columns["txt_delete_flag"]!.FillWeight = 35;
            }
            if (dgv.Columns["created_at"] != null)
            {
                dgv.Columns["created_at"]!.HeaderText = DgvAccountConstants.CreatedAt;
                dgv.Columns["created_at"]!.DisplayIndex = 4;
                dgv.Columns["created_at"]!.ReadOnly = true;
                dgv.Columns["created_at"]!.FillWeight = 50;
                dgv.Columns["created_at"]!.DefaultCellStyle.Format = "yyyy/MM/dd HH:mm:ss";
            }
            if (dgv.Columns["updated_at"] != null)
            {
                dgv.Columns["updated_at"]!.HeaderText = DgvAccountConstants.UpdatedAt;
                dgv.Columns["updated_at"]!.DisplayIndex = 5;
                dgv.Columns["updated_at"]!.ReadOnly = true;
                dgv.Columns["updated_at"]!.FillWeight = 50;
                dgv.Columns["updated_at"]!.DefaultCellStyle.Format = "yyyy/MM/dd HH:mm:ss";
            }

            // 新規追加行設定
            dgv.AllowUserToAddRows = false;

            // 行ヘッダー表示設定
            dgv.RowHeadersVisible = false;
        }

        /// <summary>
        /// ログイン履歴グリッド表示設定処理
        /// </summary>
        /// <param name="dgv">ログイン履歴グリッド</param>
        internal static void SettingDgvLoginLog(DataGridView dgv)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            // コピー設定
            dgv.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            // カラムサイズ設定
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.AllowUserToResizeColumns = true;

            // カラム各種設定
            if (dgv.Columns["id"] != null)
            {
                dgv.Columns["id"]!.Visible = false;
            }
            if (dgv.Columns["account_id"] != null)
            {
                dgv.Columns["account_id"]!.Visible = false;
            }
            if (dgv.Columns["company_name"] != null)
            {
                dgv.Columns["company_name"]!.HeaderText = DgvLoginLogConstants.CompanyName;
                dgv.Columns["company_name"]!.DisplayIndex = 1;
                dgv.Columns["company_name"]!.ReadOnly = true;
                dgv.Columns["company_name"]!.Width = 150;
            }
            if (dgv.Columns["login_id"] != null)
            {
                dgv.Columns["login_id"]!.HeaderText = DgvLoginLogConstants.AccountId;
                dgv.Columns["login_id"]!.DisplayIndex = 2;
                dgv.Columns["login_id"]!.ReadOnly = true;
                dgv.Columns["login_id"]!.Width = 150;
            }
            if (dgv.Columns["input_login_id"] != null)
            {
                dgv.Columns["input_login_id"]!.HeaderText = DgvLoginLogConstants.InputAccountId;
                dgv.Columns["input_login_id"]!.DisplayIndex = 3;
                dgv.Columns["input_login_id"]!.ReadOnly = true;
                dgv.Columns["input_login_id"]!.Width = 190;
            }
            if (dgv.Columns["status"] != null)
            {
                dgv.Columns["status"]!.Visible = false;
            }
            if (dgv.Columns["txt_status"] != null)
            {
                dgv.Columns["txt_status"]!.HeaderText = DgvLoginLogConstants.Status;
                dgv.Columns["txt_status"]!.DisplayIndex = 4;
                dgv.Columns["txt_status"]!.ReadOnly = true;
                dgv.Columns["txt_status"]!.Width = 150;
            }
            if (dgv.Columns["logged_at"] != null)
            {
                dgv.Columns["logged_at"]!.HeaderText = DgvLoginLogConstants.LoggedAt;
                dgv.Columns["logged_at"]!.DisplayIndex = 5;
                dgv.Columns["logged_at"]!.ReadOnly = true;
                dgv.Columns["logged_at"]!.Width = 155;
                dgv.Columns["logged_at"]!.DefaultCellStyle.Format = "yyyy/MM/dd HH:mm:ss";
            }
            if (dgv.Columns["ip_address"] != null)
            {
                dgv.Columns["ip_address"]!.HeaderText = DgvLoginLogConstants.IpAddress;
                dgv.Columns["ip_address"]!.DisplayIndex = 6;
                dgv.Columns["ip_address"]!.ReadOnly = true;
                dgv.Columns["ip_address"]!.Width = 110;
            }
            if (dgv.Columns["user_agent"] != null)
            {
                dgv.Columns["user_agent"]!.HeaderText = DgvLoginLogConstants.UserAgent;
                dgv.Columns["user_agent"]!.DisplayIndex = 7;
                dgv.Columns["user_agent"]!.ReadOnly = true;
                dgv.Columns["user_agent"]!.Width = 750;
            }
            

            // 新規追加行設定
            dgv.AllowUserToAddRows = false;

            // 行ヘッダー表示設定
            dgv.RowHeadersVisible = false;
        }

        /// <summary>
        /// Dgvソート処理
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dgv">データグリッドビュー</param>
        /// <param name="dgvList">DGVリスト</param>
        /// <param name="clickedColumnIndex">カラムインデックス</param>
        /// <param name="dgvName">DGV名</param>
        public static void SortDgv<T>(DataGridView dgv, List<T> dgvList, int clickedColumnIndex, string dgvName)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            // カラムオブジェクト取得
            DataGridViewColumn clickedColumn = dgv.Columns[clickedColumnIndex];

            string columnName = "";

            if (clickedColumn.HeaderText.Contains("▴"))
            {
                DefaultChangeDgv(dgv, dgvList, dgvName);
                dgv.Columns[clickedColumnIndex].HeaderText = clickedColumn.HeaderText.Replace(" ▴", "") + " ▾";
                columnName = clickedColumn.Name;
                dgvList = dgvList.AsQueryable().OrderBy($"{columnName} desc").ToList();
            }
            else if (clickedColumn.HeaderText.Contains("▾"))
            {
                DefaultChangeDgv(dgv, dgvList, dgvName);
            }
            else
            {
                DefaultChangeDgv(dgv, dgvList, dgvName);
                dgv.Columns[clickedColumnIndex].HeaderText = clickedColumn.HeaderText + " ▴";
                columnName = clickedColumn.Name;
                dgvList = dgvList.AsQueryable().OrderBy($"{columnName}").ToList();
            }
            dgv.DataSource = dgvList;
        }

        /// <summary>
        /// DGV表示初期化処理
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dgv">データグリッドビュー</param>
        /// <param name="dgvaccountDtoList">DGVリスト</param>
        /// <param name="dgvName">DGV名</param>
        /// <param name="orderByFlag">表示順初期化フラグ</param>
        public static void DefaultChangeDgv<T>(DataGridView dgv, List<T> dgvList, string dgvName, bool orderByFlag = true)
        {
            Logger.Debug($"\"{MethodBase.GetCurrentMethod()?.Name}\"メソッド通過");

            switch (dgvName)
            {
                case "dgvDeleteAccount":
                    // カラム表示名初期化
                    if (dgv.Columns["company_name"] != null)
                    {
                        dgv.Columns["company_name"]!.HeaderText = DgvAccountConstants.CompanyName;
                    }
                    if (dgv.Columns["login_id"] != null)
                    {
                        dgv.Columns["login_id"]!.HeaderText = DgvAccountConstants.AccountId;
                    }
                    if (dgv.Columns["created_at"] != null)
                    {
                        dgv.Columns["created_at"]!.HeaderText = DgvAccountConstants.CreatedAt;
                    }
                    if (dgv.Columns["updated_at"] != null)
                    {
                        dgv.Columns["updated_at"]!.HeaderText = DgvAccountConstants.UpdatedAt;
                    }
                    break;
                case "dgvViewAccount":
                    // カラム表示名初期化
                    if (dgv.Columns["id"] != null)
                    {
                        dgv.Columns["id"]!.HeaderText = DgvAccountConstants.Id;
                    }
                    if (dgv.Columns["company_name"] != null)
                    {
                        dgv.Columns["company_name"]!.HeaderText = DgvAccountConstants.CompanyName;
                    }
                    if (dgv.Columns["login_id"] != null)
                    {
                        dgv.Columns["login_id"]!.HeaderText = DgvAccountConstants.AccountId;
                    }
                    if (dgv.Columns["txt_delete_flag"] != null)
                    {
                        dgv.Columns["txt_delete_flag"]!.HeaderText = DgvAccountConstants.DeleteFlag;
                    }
                    if (dgv.Columns["created_at"] != null)
                    {
                        dgv.Columns["created_at"]!.HeaderText = DgvAccountConstants.CreatedAt;
                    }
                    if (dgv.Columns["updated_at"] != null)
                    {
                        dgv.Columns["updated_at"]!.HeaderText = DgvAccountConstants.UpdatedAt;
                    }
                    break;
                case "dgvLoginLog":
                    if (dgv.Columns["company_name"] != null)
                    {
                        dgv.Columns["company_name"]!.HeaderText = DgvLoginLogConstants.CompanyName;
                    }
                    if (dgv.Columns["login_id"] != null)
                    {
                        dgv.Columns["login_id"]!.HeaderText = DgvLoginLogConstants.AccountId;
                    }
                    if (dgv.Columns["input_login_id"] != null)
                    {
                        dgv.Columns["input_login_id"]!.HeaderText = DgvLoginLogConstants.InputAccountId;
                    }
                    if (dgv.Columns["txt_status"] != null)
                    {
                        dgv.Columns["txt_status"]!.HeaderText = DgvLoginLogConstants.Status;
                    }
                    if (dgv.Columns["logged_at"] != null)
                    {
                        dgv.Columns["logged_at"]!.HeaderText = DgvLoginLogConstants.LoggedAt;
                    }
                    if (dgv.Columns["ip_address"] != null)
                    {
                        dgv.Columns["ip_address"]!.HeaderText = DgvLoginLogConstants.IpAddress;
                    }
                    if (dgv.Columns["user_agent"] != null)
                    {
                        dgv.Columns["user_agent"]!.HeaderText = DgvLoginLogConstants.UserAgent;
                    }
                    break;
            }

            // 表示順初期化フラグがtrueの場合
            if (orderByFlag)
            {
                // データ表示順初期化
                dgvList = dgvList.AsQueryable().OrderBy("id").ToList();
            }
        }
    }
}
