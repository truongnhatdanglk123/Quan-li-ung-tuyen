#nullable disable
namespace CandidateManagement.GUI.Forms
{
    partial class frmUngTuyen
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuChucNang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTimUngVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuanLyViecLam = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpCandidateInfo = new System.Windows.Forms.GroupBox();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.clbSkills = new System.Windows.Forms.CheckedListBox();
            this.lblSkills = new System.Windows.Forms.Label();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.lblSalary = new System.Windows.Forms.Label();
            this.txtExperience = new System.Windows.Forms.TextBox();
            this.lblExperience = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvCandidates = new System.Windows.Forms.DataGridView();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatusMode = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatusCount = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.grpCandidateInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCandidates)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuChucNang});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1140, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuChucNang
            // 
            this.mnuChucNang.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTimUngVien,
            this.mnuQuanLyViecLam,
            this.mnuSep1,
            this.mnuThoat});
            this.mnuChucNang.Name = "mnuChucNang";
            this.mnuChucNang.Size = new System.Drawing.Size(84, 24);
            this.mnuChucNang.Text = "Chức năng";
            // 
            // mnuTimUngVien
            // 
            this.mnuTimUngVien.Name = "mnuTimUngVien";
            this.mnuTimUngVien.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
            this.mnuTimUngVien.Size = new System.Drawing.Size(260, 26);
            this.mnuTimUngVien.Text = "Tìm ứng viên phù hợp";
            this.mnuTimUngVien.Click += new System.EventHandler(this.mnuTimUngVien_Click);
            // 
            // mnuQuanLyViecLam
            // 
            this.mnuQuanLyViecLam.Name = "mnuQuanLyViecLam";
            this.mnuQuanLyViecLam.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.J)));
            this.mnuQuanLyViecLam.Size = new System.Drawing.Size(260, 26);
            this.mnuQuanLyViecLam.Text = "Quản lý vị trí tuyển dụng";
            this.mnuQuanLyViecLam.Click += new System.EventHandler(this.mnuQuanLyViecLam_Click);
            // 
            // mnuSep1
            // 
            this.mnuSep1.Name = "mnuSep1";
            this.mnuSep1.Size = new System.Drawing.Size(257, 6);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(260, 26);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 78, 158);
            this.lblTitle.Location = new System.Drawing.Point(16, 38);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1108, 36);
            this.lblTitle.TabIndex = 4;
            this.lblTitle.Text = "Quản lý thông tin hồ sơ ứng viên";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpCandidateInfo
            // 
            this.grpCandidateInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grpCandidateInfo.BackColor = System.Drawing.Color.White;
            this.grpCandidateInfo.Controls.Add(this.lblFullName);
            this.grpCandidateInfo.Controls.Add(this.txtFullName);
            this.grpCandidateInfo.Controls.Add(this.lblEmail);
            this.grpCandidateInfo.Controls.Add(this.txtEmail);
            this.grpCandidateInfo.Controls.Add(this.lblExperience);
            this.grpCandidateInfo.Controls.Add(this.txtExperience);
            this.grpCandidateInfo.Controls.Add(this.lblSalary);
            this.grpCandidateInfo.Controls.Add(this.txtSalary);
            this.grpCandidateInfo.Controls.Add(this.lblSkills);
            this.grpCandidateInfo.Controls.Add(this.clbSkills);
            this.grpCandidateInfo.Controls.Add(this.btnUpdate);
            this.grpCandidateInfo.Controls.Add(this.btnDelete);
            this.grpCandidateInfo.Controls.Add(this.btnReset);
            this.grpCandidateInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpCandidateInfo.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.grpCandidateInfo.Location = new System.Drawing.Point(18, 86);
            this.grpCandidateInfo.Name = "grpCandidateInfo";
            this.grpCandidateInfo.Size = new System.Drawing.Size(432, 488);
            this.grpCandidateInfo.TabIndex = 1;
            this.grpCandidateInfo.TabStop = false;
            this.grpCandidateInfo.Text = "Thông tin ứng viên";
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(237, 242, 247);
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 224);
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.btnReset.Location = new System.Drawing.Point(290, 432);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(124, 36);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "Làm mới";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(204, 49, 49);
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(154, 432);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(124, 36);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(24, 98, 194);
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(18, 432);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(124, 36);
            this.btnUpdate.TabIndex = 5;
            this.btnUpdate.Text = "Cập Nhật";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // clbSkills
            // 
            this.clbSkills.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.clbSkills.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.clbSkills.CheckOnClick = true;
            this.clbSkills.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.clbSkills.FormattingEnabled = true;
            this.clbSkills.Location = new System.Drawing.Point(182, 196);
            this.clbSkills.Name = "clbSkills";
            this.clbSkills.Size = new System.Drawing.Size(232, 212);
            this.clbSkills.TabIndex = 4;
            // 
            // lblSkills
            // 
            this.lblSkills.AutoSize = true;
            this.lblSkills.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSkills.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.lblSkills.Location = new System.Drawing.Point(16, 198);
            this.lblSkills.Name = "lblSkills";
            this.lblSkills.Size = new System.Drawing.Size(58, 17);
            this.lblSkills.TabIndex = 12;
            this.lblSkills.Text = "Kỹ Năng";
            // 
            // txtSalary
            // 
            this.txtSalary.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSalary.Location = new System.Drawing.Point(182, 152);
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.PlaceholderText = "VD: 5000 (có thể bỏ trống)";
            this.txtSalary.Size = new System.Drawing.Size(232, 25);
            this.txtSalary.TabIndex = 3;
            // 
            // lblSalary
            // 
            this.lblSalary.AutoSize = true;
            this.lblSalary.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSalary.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.lblSalary.Location = new System.Drawing.Point(16, 156);
            this.lblSalary.Name = "lblSalary";
            this.lblSalary.Size = new System.Drawing.Size(145, 17);
            this.lblSalary.TabIndex = 11;
            this.lblSalary.Text = "Mức lương mong muốn";
            // 
            // txtExperience
            // 
            this.txtExperience.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtExperience.Location = new System.Drawing.Point(182, 112);
            this.txtExperience.Name = "txtExperience";
            this.txtExperience.PlaceholderText = "VD: 2 (có thể bỏ trống)";
            this.txtExperience.Size = new System.Drawing.Size(232, 25);
            this.txtExperience.TabIndex = 2;
            // 
            // lblExperience
            // 
            this.lblExperience.AutoSize = true;
            this.lblExperience.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblExperience.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.lblExperience.Location = new System.Drawing.Point(16, 116);
            this.lblExperience.Name = "lblExperience";
            this.lblExperience.Size = new System.Drawing.Size(128, 17);
            this.lblExperience.TabIndex = 10;
            this.lblExperience.Text = "Số năm kinh nghiệm";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEmail.Location = new System.Drawing.Point(182, 72);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(232, 25);
            this.txtEmail.TabIndex = 1;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.lblEmail.Location = new System.Drawing.Point(16, 76);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(39, 17);
            this.lblEmail.TabIndex = 9;
            this.lblEmail.Text = "Email";
            // 
            // txtFullName
            // 
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFullName.Location = new System.Drawing.Point(182, 32);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(232, 25);
            this.txtFullName.TabIndex = 0;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.lblFullName.Location = new System.Drawing.Point(16, 36);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(107, 17);
            this.lblFullName.TabIndex = 8;
            this.lblFullName.Text = "Họ Tên Ứng Viên";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.lblSearch.Location = new System.Drawing.Point(468, 92);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(102, 17);
            this.lblSearch.TabIndex = 5;
            this.lblSearch.Text = "Tìm kiếm nhanh:";
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(580, 88);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Nhập tên, email hoặc kỹ năng ứng viên...";
            this.txtSearch.Size = new System.Drawing.Size(542, 25);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // dgvCandidates
            // 
            this.dgvCandidates.AllowUserToAddRows = false;
            this.dgvCandidates.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvCandidates.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCandidates.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCandidates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCandidates.BackgroundColor = System.Drawing.Color.White;
            this.dgvCandidates.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvCandidates.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(24, 78, 158);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCandidates.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCandidates.ColumnHeadersHeight = 36;
            this.dgvCandidates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCandidates.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvCandidates.EnableHeadersVisualStyles = false;
            this.dgvCandidates.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvCandidates.Location = new System.Drawing.Point(468, 122);
            this.dgvCandidates.MultiSelect = false;
            this.dgvCandidates.Name = "dgvCandidates";
            this.dgvCandidates.ReadOnly = true;
            this.dgvCandidates.RowHeadersVisible = false;
            this.dgvCandidates.RowTemplate.Height = 30;
            this.dgvCandidates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCandidates.Size = new System.Drawing.Size(654, 452);
            this.dgvCandidates.TabIndex = 3;
            this.dgvCandidates.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCandidates_CellClick);
            this.dgvCandidates.SelectionChanged += new System.EventHandler(this.dgvCandidates_SelectionChanged);
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatusMode,
            this.lblStatusCount});
            this.statusStrip1.Location = new System.Drawing.Point(0, 588);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1140, 24);
            this.statusStrip1.TabIndex = 6;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblStatusMode
            // 
            this.lblStatusMode.Name = "lblStatusMode";
            this.lblStatusMode.Size = new System.Drawing.Size(999, 19);
            this.lblStatusMode.Spring = true;
            this.lblStatusMode.Text = "Chế độ: Thêm ứng viên mới";
            this.lblStatusMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatusCount
            // 
            this.lblStatusCount.Name = "lblStatusCount";
            this.lblStatusCount.Size = new System.Drawing.Size(126, 19);
            this.lblStatusCount.Text = "Tổng số ứng viên: 0";
            // 
            // frmUngTuyen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(1140, 612);
            this.Controls.Add(this.dgvCandidates);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.grpCandidateInfo);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.statusStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(920, 560);
            this.Name = "frmUngTuyen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ứng tuyển";
            this.Load += new System.EventHandler(this.frmUngTuyen_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.grpCandidateInfo.ResumeLayout(false);
            this.grpCandidateInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCandidates)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuChucNang;
        private System.Windows.Forms.ToolStripMenuItem mnuTimUngVien;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanLyViecLam;
        private System.Windows.Forms.ToolStripSeparator mnuSep1;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpCandidateInfo;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblExperience;
        private System.Windows.Forms.TextBox txtExperience;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.Label lblSkills;
        private System.Windows.Forms.CheckedListBox clbSkills;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvCandidates;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusMode;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusCount;
    }
}
