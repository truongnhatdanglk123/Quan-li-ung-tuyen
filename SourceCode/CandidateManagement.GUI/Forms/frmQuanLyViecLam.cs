using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CandidateManagement.BUS.DTOs;
using CandidateManagement.BUS.Services;

namespace CandidateManagement.GUI.Forms
{
    public partial class frmQuanLyViecLam : Form
    {
        private readonly IJobService? _jobService;
        private readonly ISkillService? _skillService;
        private int? _selectedJobId;
        private bool _isBinding;

        public frmQuanLyViecLam()
        {
            InitializeComponent();
        }

        public frmQuanLyViecLam(IJobService jobService, ISkillService skillService) : this()
        {
            _jobService = jobService;
            _skillService = skillService;

            ConfigureGrid();
        }

        private void ConfigureGrid()
        {
            dgvJobs.AutoGenerateColumns = false;
            dgvJobs.Columns.Clear();

            dgvJobs.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "JobId",
                DataPropertyName = nameof(JobDto.JobId),
                FillWeight = 50
            });
            dgvJobs.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Vị trí tuyển dụng",
                DataPropertyName = nameof(JobDto.JobTitle),
                FillWeight = 185
            });
            dgvJobs.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Kỹ năng",
                DataPropertyName = nameof(JobDto.RequiredSkillName),
                FillWeight = 135
            });
            dgvJobs.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "KN (năm)",
                DataPropertyName = nameof(JobDto.RequiredExperience),
                FillWeight = 85,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvJobs.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Lương tối đa",
                DataPropertyName = nameof(JobDto.RequiredMaxSalary),
                FillWeight = 105,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "0.##",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
        }

        private void frmQuanLyViecLam_Load(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _skillService == null || _jobService == null)
            {
                return;
            }

            var skills = _skillService.GetAllSkills();
            cboSkill.DisplayMember = nameof(SkillDto.SkillName);
            cboSkill.ValueMember = nameof(SkillDto.SkillNo);
            cboSkill.DataSource = skills.ToList();

            LoadJobs();
        }

        private void LoadJobs(int? selectJobId = null)
        {
            if (_jobService == null) return;
            _isBinding = true;
            try
            {
                var jobs = _jobService.GetAllJobs();
                dgvJobs.DataSource = null;
                dgvJobs.DataSource = jobs.ToList();
                dgvJobs.ClearSelection();
            }
            finally
            {
                _isBinding = false;
            }

            if (selectJobId.HasValue)
            {
                foreach (DataGridViewRow row in dgvJobs.Rows)
                {
                    if (row.DataBoundItem is JobDto dto && dto.JobId == selectJobId.Value)
                    {
                        row.Selected = true;
                        dgvJobs.CurrentCell = row.Cells[0];
                        BindJob(dto);
                        return;
                    }
                }
            }
            else if (dgvJobs.Rows.Count > 0)
            {
                dgvJobs.Rows[0].Selected = true;
                dgvJobs.CurrentCell = dgvJobs.Rows[0].Cells[0];
                BindJob((JobDto)dgvJobs.Rows[0].DataBoundItem);
                return;
            }

            ClearInputs();
        }

        private void BindJob(JobDto job)
        {
            _selectedJobId = job.JobId;
            txtJobTitle.Text = job.JobTitle;
            cboSkill.SelectedValue = job.RequiredSkillId;
            numExperience.Value = Math.Clamp(job.RequiredExperience, (int)numExperience.Minimum, (int)numExperience.Maximum);
            txtMaxSalary.Text = job.RequiredMaxSalary.ToString("0.##", CultureInfo.InvariantCulture);
            txtDescription.Text = job.JobDescription;
        }

        private void ClearInputs()
        {
            _selectedJobId = null;
            txtJobTitle.Clear();
            if (cboSkill.Items.Count > 0) cboSkill.SelectedIndex = 0;
            numExperience.Value = 1;
            txtMaxSalary.Clear();
            txtDescription.Clear();
            dgvJobs.ClearSelection();
            txtJobTitle.Focus();
        }

        private void dgvJobs_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isBinding) return;
            var row = dgvJobs.SelectedRows.Count > 0 ? dgvJobs.SelectedRows[0] : dgvJobs.CurrentRow;
            if (row?.DataBoundItem is JobDto dto)
            {
                BindJob(dto);
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (_jobService == null) return;
            if (!decimal.TryParse(txtMaxSalary.Text.Trim().Replace(",", ""), NumberStyles.Number, CultureInfo.InvariantCulture, out var maxSalary))
            {
                MessageBox.Show("Mức lương tối đa phải là số hợp lệ.", "Dữ liệu không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaxSalary.Focus();
                return;
            }

            if (cboSkill.SelectedValue is not int skillId)
            {
                MessageBox.Show("Vui lòng chọn kỹ năng yêu cầu.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = _jobService.SaveJob(new JobSaveRequest
            {
                JobId = _selectedJobId,
                JobTitle = txtJobTitle.Text,
                JobDescription = txtDescription.Text,
                RequiredSkillId = skillId,
                RequiredExperience = (int)numExperience.Value,
                RequiredMaxSalary = maxSalary
            });

            MessageBox.Show(result.Message, result.Success ? "Thành công" : "Thông báo",
                MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (result.Success)
            {
                LoadJobs(result.Data?.JobId);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_jobService == null) return;
            if (!_selectedJobId.HasValue)
            {
                MessageBox.Show("Vui lòng chọn một vị trí tuyển dụng để xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa vị trí '{txtJobTitle.Text}'?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            var result = _jobService.DeleteJob(_selectedJobId.Value);
            MessageBox.Show(result.Message, result.Success ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (result.Success)
            {
                LoadJobs();
            }
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            ClearInputs();
        }
    }
}
