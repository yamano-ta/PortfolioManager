namespace Forms.PortfolioManager
{
    partial class frmPortfolioManager
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControlPortfolioManager = new TabControl();
            tabAccountEdit = new TabPage();
            lblWarningPass = new Label();
            lblWarningAccountId = new Label();
            BtnChangePass = new Button();
            txtAccountId = new TextBox();
            label5 = new Label();
            label4 = new Label();
            txtPass = new TextBox();
            txtCompanyName = new TextBox();
            label3 = new Label();
            btnInsertOrUpdate = new Button();
            btnUpdateDeleteAccount = new Button();
            btnDelete = new Button();
            dgvDeleteAccount = new DataGridView();
            label2 = new Label();
            label1 = new Label();
            tabAccountView = new TabPage();
            btnUpdateViewAccount = new Button();
            dgvViewAccount = new DataGridView();
            label6 = new Label();
            tabLoginLog = new TabPage();
            txtLoginLogViewCount = new TextBox();
            label8 = new Label();
            btnUpdateLoginLog = new Button();
            dgvLoginLog = new DataGridView();
            label7 = new Label();
            tabControlPortfolioManager.SuspendLayout();
            tabAccountEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeleteAccount).BeginInit();
            tabAccountView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvViewAccount).BeginInit();
            tabLoginLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoginLog).BeginInit();
            SuspendLayout();
            // 
            // tabControlPortfolioManager
            // 
            tabControlPortfolioManager.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControlPortfolioManager.Controls.Add(tabAccountEdit);
            tabControlPortfolioManager.Controls.Add(tabAccountView);
            tabControlPortfolioManager.Controls.Add(tabLoginLog);
            tabControlPortfolioManager.Location = new Point(14, 16);
            tabControlPortfolioManager.Margin = new Padding(3, 4, 3, 4);
            tabControlPortfolioManager.Name = "tabControlPortfolioManager";
            tabControlPortfolioManager.SelectedIndex = 0;
            tabControlPortfolioManager.Size = new Size(1326, 823);
            tabControlPortfolioManager.TabIndex = 0;
            // 
            // tabAccountEdit
            // 
            tabAccountEdit.Controls.Add(lblWarningPass);
            tabAccountEdit.Controls.Add(lblWarningAccountId);
            tabAccountEdit.Controls.Add(BtnChangePass);
            tabAccountEdit.Controls.Add(txtAccountId);
            tabAccountEdit.Controls.Add(label5);
            tabAccountEdit.Controls.Add(label4);
            tabAccountEdit.Controls.Add(txtPass);
            tabAccountEdit.Controls.Add(txtCompanyName);
            tabAccountEdit.Controls.Add(label3);
            tabAccountEdit.Controls.Add(btnInsertOrUpdate);
            tabAccountEdit.Controls.Add(btnUpdateDeleteAccount);
            tabAccountEdit.Controls.Add(btnDelete);
            tabAccountEdit.Controls.Add(dgvDeleteAccount);
            tabAccountEdit.Controls.Add(label2);
            tabAccountEdit.Controls.Add(label1);
            tabAccountEdit.Location = new Point(4, 29);
            tabAccountEdit.Margin = new Padding(3, 4, 3, 4);
            tabAccountEdit.Name = "tabAccountEdit";
            tabAccountEdit.Padding = new Padding(3, 4, 3, 4);
            tabAccountEdit.Size = new Size(1318, 790);
            tabAccountEdit.TabIndex = 0;
            tabAccountEdit.Text = "アカウント管理";
            tabAccountEdit.UseVisualStyleBackColor = true;
            // 
            // lblWarningPass
            // 
            lblWarningPass.AutoSize = true;
            lblWarningPass.Font = new Font("Yu Gothic UI", 9F);
            lblWarningPass.ForeColor = Color.Red;
            lblWarningPass.Location = new Point(34, 404);
            lblWarningPass.Name = "lblWarningPass";
            lblWarningPass.Size = new Size(0, 20);
            lblWarningPass.TabIndex = 14;
            // 
            // lblWarningAccountId
            // 
            lblWarningAccountId.AutoSize = true;
            lblWarningAccountId.Font = new Font("Yu Gothic UI", 9F);
            lblWarningAccountId.ForeColor = Color.Red;
            lblWarningAccountId.Location = new Point(34, 300);
            lblWarningAccountId.Name = "lblWarningAccountId";
            lblWarningAccountId.Size = new Size(0, 20);
            lblWarningAccountId.TabIndex = 13;
            // 
            // BtnChangePass
            // 
            BtnChangePass.Font = new Font("Yu Gothic UI", 11F);
            BtnChangePass.Location = new Point(34, 449);
            BtnChangePass.Margin = new Padding(3, 4, 3, 4);
            BtnChangePass.Name = "BtnChangePass";
            BtnChangePass.Size = new Size(137, 40);
            BtnChangePass.TabIndex = 12;
            BtnChangePass.Text = "パスワード変更";
            BtnChangePass.UseVisualStyleBackColor = true;
            BtnChangePass.Click += BtnChangePass_Click;
            // 
            // txtAccountId
            // 
            txtAccountId.Font = new Font("Yu Gothic UI", 11F);
            txtAccountId.ImeMode = ImeMode.Disable;
            txtAccountId.Location = new Point(34, 261);
            txtAccountId.Margin = new Padding(3, 4, 3, 4);
            txtAccountId.Name = "txtAccountId";
            txtAccountId.Size = new Size(475, 32);
            txtAccountId.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Yu Gothic UI", 13F);
            label5.Location = new Point(34, 224);
            label5.Name = "label5";
            label5.Size = new Size(114, 30);
            label5.TabIndex = 10;
            label5.Text = "アカウントID";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Yu Gothic UI", 13F);
            label4.Location = new Point(34, 328);
            label4.Name = "label4";
            label4.Size = new Size(94, 30);
            label4.TabIndex = 9;
            label4.Text = "パスワード";
            // 
            // txtPass
            // 
            txtPass.Font = new Font("Yu Gothic UI", 11F);
            txtPass.ImeMode = ImeMode.Disable;
            txtPass.Location = new Point(34, 365);
            txtPass.Margin = new Padding(3, 4, 3, 4);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(475, 32);
            txtPass.TabIndex = 8;
            // 
            // txtCompanyName
            // 
            txtCompanyName.Font = new Font("Yu Gothic UI", 11F);
            txtCompanyName.Location = new Point(34, 157);
            txtCompanyName.Margin = new Padding(3, 4, 3, 4);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new Size(475, 32);
            txtCompanyName.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic UI", 13F);
            label3.Location = new Point(34, 120);
            label3.Name = "label3";
            label3.Size = new Size(57, 30);
            label3.TabIndex = 6;
            label3.Text = "名前";
            // 
            // btnInsertOrUpdate
            // 
            btnInsertOrUpdate.Font = new Font("Yu Gothic UI", 11F);
            btnInsertOrUpdate.Location = new Point(395, 449);
            btnInsertOrUpdate.Margin = new Padding(3, 4, 3, 4);
            btnInsertOrUpdate.Name = "btnInsertOrUpdate";
            btnInsertOrUpdate.Size = new Size(114, 40);
            btnInsertOrUpdate.TabIndex = 5;
            btnInsertOrUpdate.Text = "登録";
            btnInsertOrUpdate.UseVisualStyleBackColor = true;
            btnInsertOrUpdate.Click += btnInsertOrUpdate_Click;
            // 
            // btnUpdateDeleteAccount
            // 
            btnUpdateDeleteAccount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUpdateDeleteAccount.Font = new Font("Yu Gothic UI", 11F);
            btnUpdateDeleteAccount.Location = new Point(578, 719);
            btnUpdateDeleteAccount.Margin = new Padding(3, 4, 3, 4);
            btnUpdateDeleteAccount.Name = "btnUpdateDeleteAccount";
            btnUpdateDeleteAccount.Size = new Size(114, 40);
            btnUpdateDeleteAccount.TabIndex = 4;
            btnUpdateDeleteAccount.Text = "一覧更新";
            btnUpdateDeleteAccount.UseVisualStyleBackColor = true;
            btnUpdateDeleteAccount.Click += btnUpdateDeleteAccount_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDelete.Font = new Font("Yu Gothic UI", 11F);
            btnDelete.Location = new Point(1168, 719);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(114, 40);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "削除";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvDeleteAccount
            // 
            dgvDeleteAccount.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDeleteAccount.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeleteAccount.Location = new Point(578, 80);
            dgvDeleteAccount.Margin = new Padding(3, 4, 3, 4);
            dgvDeleteAccount.Name = "dgvDeleteAccount";
            dgvDeleteAccount.RowHeadersWidth = 51;
            dgvDeleteAccount.Size = new Size(704, 631);
            dgvDeleteAccount.TabIndex = 2;
            dgvDeleteAccount.ColumnHeaderMouseClick += dgvDeleteAccount_ColumnHeaderMouseClick;
            dgvDeleteAccount.ColumnHeaderMouseDoubleClick += dgvDeleteAccount_ColumnHeaderMouseClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic UI", 18F);
            label2.Location = new Point(578, 27);
            label2.Name = "label2";
            label2.Size = new Size(188, 41);
            label2.TabIndex = 1;
            label2.Text = "アカウント削除";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic UI", 18F);
            label1.Location = new Point(34, 27);
            label1.Name = "label1";
            label1.Size = new Size(263, 41);
            label1.TabIndex = 0;
            label1.Text = "アカウント登録・更新";
            // 
            // tabAccountView
            // 
            tabAccountView.Controls.Add(btnUpdateViewAccount);
            tabAccountView.Controls.Add(dgvViewAccount);
            tabAccountView.Controls.Add(label6);
            tabAccountView.Location = new Point(4, 29);
            tabAccountView.Margin = new Padding(3, 4, 3, 4);
            tabAccountView.Name = "tabAccountView";
            tabAccountView.Padding = new Padding(3, 4, 3, 4);
            tabAccountView.Size = new Size(1318, 790);
            tabAccountView.TabIndex = 2;
            tabAccountView.Text = "アカウント一覧";
            tabAccountView.UseVisualStyleBackColor = true;
            // 
            // btnUpdateViewAccount
            // 
            btnUpdateViewAccount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUpdateViewAccount.Font = new Font("Yu Gothic UI", 11F);
            btnUpdateViewAccount.Location = new Point(34, 719);
            btnUpdateViewAccount.Margin = new Padding(3, 4, 3, 4);
            btnUpdateViewAccount.Name = "btnUpdateViewAccount";
            btnUpdateViewAccount.Size = new Size(114, 40);
            btnUpdateViewAccount.TabIndex = 6;
            btnUpdateViewAccount.Text = "一覧更新";
            btnUpdateViewAccount.UseVisualStyleBackColor = true;
            btnUpdateViewAccount.Click += btnUpdateViewAccount_Click;
            // 
            // dgvViewAccount
            // 
            dgvViewAccount.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvViewAccount.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvViewAccount.Location = new Point(34, 80);
            dgvViewAccount.Margin = new Padding(3, 4, 3, 4);
            dgvViewAccount.Name = "dgvViewAccount";
            dgvViewAccount.RowHeadersWidth = 51;
            dgvViewAccount.Size = new Size(1248, 631);
            dgvViewAccount.TabIndex = 3;
            dgvViewAccount.ColumnHeaderMouseClick += dgvViewAccount_ColumnHeaderMouseClick;
            dgvViewAccount.ColumnHeaderMouseDoubleClick += dgvViewAccount_ColumnHeaderMouseClick;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic UI", 18F);
            label6.Location = new Point(34, 27);
            label6.Name = "label6";
            label6.Size = new Size(188, 41);
            label6.TabIndex = 1;
            label6.Text = "アカウント一覧";
            // 
            // tabLoginLog
            // 
            tabLoginLog.Controls.Add(txtLoginLogViewCount);
            tabLoginLog.Controls.Add(label8);
            tabLoginLog.Controls.Add(btnUpdateLoginLog);
            tabLoginLog.Controls.Add(dgvLoginLog);
            tabLoginLog.Controls.Add(label7);
            tabLoginLog.Location = new Point(4, 29);
            tabLoginLog.Margin = new Padding(3, 4, 3, 4);
            tabLoginLog.Name = "tabLoginLog";
            tabLoginLog.Padding = new Padding(3, 4, 3, 4);
            tabLoginLog.Size = new Size(1318, 790);
            tabLoginLog.TabIndex = 1;
            tabLoginLog.Text = "ログイン履歴";
            tabLoginLog.UseVisualStyleBackColor = true;
            // 
            // txtLoginLogViewCount
            // 
            txtLoginLogViewCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtLoginLogViewCount.Font = new Font("Yu Gothic UI", 11F);
            txtLoginLogViewCount.Location = new Point(1214, 36);
            txtLoginLogViewCount.Margin = new Padding(3, 4, 3, 4);
            txtLoginLogViewCount.Name = "txtLoginLogViewCount";
            txtLoginLogViewCount.Size = new Size(68, 32);
            txtLoginLogViewCount.TabIndex = 9;
            txtLoginLogViewCount.Text = "300";
            txtLoginLogViewCount.TextAlign = HorizontalAlignment.Right;
            txtLoginLogViewCount.KeyPress += txtLoginLogViewCount_KeyPress;
            txtLoginLogViewCount.Leave += txtLoginLogViewCount_Leave;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Font = new Font("Yu Gothic UI", 11F);
            label8.Location = new Point(1120, 41);
            label8.Name = "label8";
            label8.Size = new Size(107, 25);
            label8.TabIndex = 8;
            label8.Text = "表示件数：";
            // 
            // btnUpdateLoginLog
            // 
            btnUpdateLoginLog.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUpdateLoginLog.Font = new Font("Yu Gothic UI", 11F);
            btnUpdateLoginLog.Location = new Point(34, 719);
            btnUpdateLoginLog.Margin = new Padding(3, 4, 3, 4);
            btnUpdateLoginLog.Name = "btnUpdateLoginLog";
            btnUpdateLoginLog.Size = new Size(114, 40);
            btnUpdateLoginLog.TabIndex = 7;
            btnUpdateLoginLog.Text = "一覧更新";
            btnUpdateLoginLog.UseVisualStyleBackColor = true;
            btnUpdateLoginLog.Click += btnUpdateLoginLog_Click;
            // 
            // dgvLoginLog
            // 
            dgvLoginLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLoginLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoginLog.Location = new Point(34, 80);
            dgvLoginLog.Margin = new Padding(3, 4, 3, 4);
            dgvLoginLog.Name = "dgvLoginLog";
            dgvLoginLog.RowHeadersWidth = 51;
            dgvLoginLog.Size = new Size(1248, 631);
            dgvLoginLog.TabIndex = 4;
            dgvLoginLog.ColumnHeaderMouseClick += dgvLoginLog_ColumnHeaderMouseClick;
            dgvLoginLog.ColumnHeaderMouseDoubleClick += dgvLoginLog_ColumnHeaderMouseClick;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Yu Gothic UI", 18F);
            label7.Location = new Point(34, 27);
            label7.Name = "label7";
            label7.Size = new Size(164, 41);
            label7.TabIndex = 2;
            label7.Text = "ログイン履歴";
            // 
            // frmPortfolioManager
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1353, 855);
            Controls.Add(tabControlPortfolioManager);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmPortfolioManager";
            Text = "ポートフォリオサイト管理ツール";
            Load += frmPortfolioManager_Load;
            tabControlPortfolioManager.ResumeLayout(false);
            tabAccountEdit.ResumeLayout(false);
            tabAccountEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeleteAccount).EndInit();
            tabAccountView.ResumeLayout(false);
            tabAccountView.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvViewAccount).EndInit();
            tabLoginLog.ResumeLayout(false);
            tabLoginLog.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoginLog).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControlPortfolioManager;
        private TabPage tabAccountEdit;
        private TabPage tabLoginLog;
        private Label label1;
        private Label label2;
        private TabPage tabAccountView;
        private Button btnDelete;
        private DataGridView dgvDeleteAccount;
        private Button btnUpdateDeleteAccount;
        private Button btnInsertOrUpdate;
        private TextBox txtPass;
        private TextBox txtCompanyName;
        private Label label3;
        private TextBox txtAccountId;
        private Label label5;
        private Label label4;
        private Button BtnChangePass;
        private Label label6;
        private Label label7;
        private DataGridView dgvViewAccount;
        private DataGridView dgvLoginLog;
        private Button btnUpdateViewAccount;
        private Button btnUpdateLoginLog;
        private Label lblWarningAccountId;
        private Label lblWarningPass;
        private TextBox txtLoginLogViewCount;
        private Label label8;
    }
}
