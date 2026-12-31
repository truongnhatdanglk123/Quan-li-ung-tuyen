#nullable disable
namespace CandidateManagement.GUI.Forms
{
    partial class frmTimUngVien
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
            this.lblJobTitle = new System.Windows.Forms.Label();
            this.cboJob = new System.Windows.Forms.ComboBox();
            this.grpJobDescription = new System.Windows.Forms.GroupBox();
            this.txtJobDescription = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtReqSkill = new System.Windows.Forms.TextBox();
            this.lblReqSkill = new System.Windows.Forms.Label();
            this.txtReqMaxSalary = new System.Windows.Forms.TextBox();
            this.lblReqSalary = new System.Windows.Forms.Label();
            this.txtReqExperience = new System.Windows.Forms.TextBox();
            this.lblReqExp = new System.Windows.Forms.Label();
            this.lblSuitableHeader = new System.Windows.Forms.Label();
            this.lblMatchCount = new System.Windows.Forms.Label();
            this.dgvSuitableCandidates = new System.Windows.Forms.DataGridView();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpJobDescription.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuitableCandidates)).BeginInit();
            this.SuspendLayout();
            // 
            // lblJobTitle
            // 
            this.lblJobTitle.AutoSize = true;
            this.lblJobTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblJobTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblJobTitle.Location = new System.Drawing.Point(22, 24);
            this.lblJobTitle.Name = "lblJobTitle";
            this.lblJobTitle.Size = new System.Drawing.Size(112, 17);
            this.lblJobTitle.TabIndex = 5;
            this.lblJobTitle.Text = "Vị trí ứng tuyển";
            // 
            // cboJob
            // 
            this.cboJob.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboJob.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboJob.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboJob.FormattingEnabled = true;
            this.cboJob.Location = new System.Drawing.Point(150, 20);
            this.cboJob.Name = "cboJob";
            this.cboJob.Size = new System.Drawing.Size(440, 25);
            this.cboJob.TabIndex = 0;
            this.cboJob.SelectedIndexChanged += new System.EventHandler(this.cboJob_SelectedIndexChanged);
            // 
            // grpJobDescription
            // 
            this.grpJobDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpJobDescription.BackColor = System.Drawing.Color.White;
            this.grpJobDescription.Controls.Add(this.lblReqExp);
            this.grpJobDescription.Controls.Add(this.txtReqExperience);
            this.grpJobDescription.Controls.Add(this.lblReqSalary);
            this.grpJobDescription.Controls.Add(this.txtReqMaxSalary);
            this.grpJobDescription.Controls.Add(this.lblReqSkill);
            this.grpJobDescription.Controls.Add(this.txtReqSkill);
            this.grpJobDescription.Controls.Add(this.lblDescription);
            this.grpJobDescription.Controls.Add(this.txtJobDescription);
            this.grpJobDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpJobDescription.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.grpJobDescription.Location = new System.Drawing.Point(22, 58);
            this.grpJobDescription.Name = "grpJobDescription";
            this.grpJobDescription.Size = new System.Drawing.Size(746, 178);
            this.grpJobDescription.TabIndex = 1;
            this.grpJobDescription.TabStop = false;
            this.grpJobDescription.Text = "Thông tin mô tả";
            // 
            // txtJobDescription
            // 
            this.txtJobDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtJobDescription.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtJobDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtJobDescription.Location = new System.Drawing.Point(216, 136);
            this.txtJobDescription.Name = "txtJobDescription";
            this.txtJobDescription.ReadOnly = true;
            this.txtJobDescription.Size = new System.Drawing.Size(506, 25);
            this.txtJobDescription.TabIndex = 7;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDescription.Location = new System.Drawing.Point(22, 140);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(107, 17);
            this.lblDescription.TabIndex = 6;
            this.lblDescription.Text = "Mô tả công việc";
            // 
            // txtReqSkill
            // 
            this.txtReqSkill.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtReqSkill.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtReqSkill.Location = new System.Drawing.Point(216, 100);
            this.txtReqSkill.Name = "txtReqSkill";
            this.txtReqSkill.ReadOnly = true;
            this.txtReqSkill.Size = new System.Drawing.Size(260, 25);
            this.txtReqSkill.TabIndex = 5;
            // 
            // lblReqSkill
            // 
            this.lblReqSkill.AutoSize = true;
            this.lblReqSkill.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblReqSkill.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblReqSkill.Location = new System.Drawing.Point(22, 104);
            this.lblReqSkill.Name = "lblReqSkill";
            this.lblReqSkill.Size = new System.Drawing.Size(33, 17);
            this.lblReqSkill.TabIndex = 4;
            this.lblReqSkill.Text = "Skill";
            // 
            // txtReqMaxSalary
            // 
            this.txtReqMaxSalary.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtReqMaxSalary.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtReqMaxSalary.Location = new System.Drawing.Point(216, 64);
            this.txtReqMaxSalary.Name = "txtReqMaxSalary";
            this.txtReqMaxSalary.ReadOnly = true;
            this.txtReqMaxSalary.Size = new System.Drawing.Size(190, 25);
            this.txtReqMaxSalary.TabIndex = 3;
            // 
            // lblReqSalary
            // 
            this.lblReqSalary.AutoSize = true;
            this.lblReqSalary.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblReqSalary.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblReqSalary.Location = new System.Drawing.Point(22, 68);
            this.lblReqSalary.Name = "lblReqSalary";
            this.lblReqSalary.Size = new System.Drawing.Size(112, 17);
            this.lblReqSalary.TabIndex = 2;
            this.lblReqSalary.Text = "Mức lương tối đa";
            // 
            // txtReqExperience
            // 
            this.txtReqExperience.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtReqExperience.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtReqExperience.Location = new System.Drawing.Point(216, 28);
            this.txtReqExperience.Name = "txtReqExperience";
            this.txtReqExperience.ReadOnly = true;
            this.txtReqExperience.Size = new System.Drawing.Size(190, 25);
            this.txtReqExperience.TabIndex = 1;
            // 
            // lblReqExp
            // 
            this.lblReqExp.AutoSize = true;
            this.lblReqExp.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblReqExp.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblReqExp.Location = new System.Drawing.Point(22, 32);
            this.lblReqExp.Name = "lblReqExp";
            this.lblReqExp.Size = new System.Drawing.Size(173, 17);
            this.lblReqExp.TabIndex = 0;
            this.lblReqExp.Text = "Yêu cầu kinh nghiệm ít nhất";
            // 
            // lblSuitableHeader
            // 
            this.lblSuitableHeader.AutoSize = true;
            this.lblSuitableHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSuitableHeader.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblSuitableHeader.Location = new System.Drawing.Point(22, 248);
            this.lblSuitableHeader.Name = "lblSuitableHeader";
            this.lblSuitableHeader.Size = new System.Drawing.Size(130, 19);
            this.lblSuitableHeader.TabIndex = 6;
            this.lblSuitableHeader.Text = "Ứng viên phù hợp";
            // 
            // lblMatchCount
            // 
            this.lblMatchCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMatchCount.AutoSize = true;
            this.lblMatchCount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblMatchCount.ForeColor = System.Drawing.Color.FromArgb(24, 98, 194);
            this.lblMatchCount.Location = new System.Drawing.Point(560, 250);
            this.lblMatchCount.Name = "lblMatchCount";
            this.lblMatchCount.Size = new System.Drawing.Size(132, 17);
            this.lblMatchCount.TabIndex = 7;
            this.lblMatchCount.Text = "Tìm thấy: 0 ứng viên";
            // 
            // dgvSuitableCandidates
            // 
            this.dgvSuitableCandidates.AllowUserToAddRows = false;
            this.dgvSuitableCandidates.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvSuitableCandidates.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSuitableCandidates.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSuitableCandidates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuitableCandidates.BackgroundColor = System.Drawing.Color.White;
            this.dgvSuitableCandidates.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvSuitableCandidates.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(24, 78, 158);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSuitableCandidates.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSuitableCandidates.ColumnHeadersHeight = 34;
            this.dgvSuitableCandidates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSuitableCandidates.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvSuitableCandidates.EnableHeadersVisualStyles = false;
            this.dgvSuitableCandidates.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvSuitableCandidates.Location = new System.Drawing.Point(22, 276);
            this.dgvSuitableCandidates.MultiSelect = false;
            this.dgvSuitableCandidates.Name = "dgvSuitableCandidates";
            this.dgvSuitableCandidates.ReadOnly = true;
            this.dgvSuitableCandidates.RowHeadersVisible = false;
            this.dgvSuitableCandidates.RowTemplate.Height = 30;
            this.dgvSuitableCandidates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuitableCandidates.Size = new System.Drawing.Size(746, 248);
            this.dgvSuitableCandidates.TabIndex = 2;
            // 
            // btnExport
            // 
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(22, 132, 74);
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(546, 538);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(110, 36);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(237, 242, 247);
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 224);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.btnClose.Location = new System.Drawing.Point(666, 538);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(102, 36);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Đóng";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmTimUngVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(790, 592);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.dgvSuitableCandidates);
            this.Controls.Add(this.lblMatchCount);
            this.Controls.Add(this.lblSuitableHeader);
            this.Controls.Add(this.grpJobDescription);
            this.Controls.Add(this.cboJob);
            this.Controls.Add(this.lblJobTitle);
            this.MinimumSize = new System.Drawing.Size(680, 500);
            this.Name = "frmTimUngVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmTimUngVien - Tìm ứng viên phù hợp";
            this.Load += new System.EventHandler(this.frmTimUngVien_Load);
            this.grpJobDescription.ResumeLayout(false);
            this.grpJobDescription.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuitableCandidates)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblJobTitle;
        private System.Windows.Forms.ComboBox cboJob;
        private System.Windows.Forms.GroupBox grpJobDescription;
        private System.Windows.Forms.Label lblReqExp;
        private System.Windows.Forms.TextBox txtReqExperience;
        private System.Windows.Forms.Label lblReqSalary;
        private System.Windows.Forms.TextBox txtReqMaxSalary;
        private System.Windows.Forms.Label lblReqSkill;
        private System.Windows.Forms.TextBox txtReqSkill;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtJobDescription;
        private System.Windows.Forms.Label lblSuitableHeader;
        private System.Windows.Forms.Label lblMatchCount;
        private System.Windows.Forms.DataGridView dgvSuitableCandidates;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClose;
    }
}
