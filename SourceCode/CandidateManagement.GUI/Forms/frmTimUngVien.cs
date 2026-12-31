using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CandidateManagement.BUS.DTOs;
using CandidateManagement.BUS.Services;

namespace CandidateManagement.GUI.Forms
{
    public partial class frmTimUngVien : Form
    {
        private readonly IJobService? _jobService;
        private readonly IExportService? _exportService;

        private IReadOnlyList<JobDto> _jobs = Array.Empty<JobDto>();
        private IReadOnlyList<CandidateDto> _matchedCandidates = Array.Empty<CandidateDto>();
        private JobDto? _selectedJob;

        public frmTimUngVien()
        {
            InitializeComponent();
        }

        public frmTimUngVien(IJobService jobService, IExportService exportService) : this()
        {
            _jobService = jobService;
            _exportService = exportService;

            ConfigureGridColumns();
        }

        private void ConfigureGridColumns()
        {
            dgvSuitableCandidates.AutoGenerateColumns = false;
            dgvSuitableCandidates.Columns.Clear();

            dgvSuitableCandidates.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCVNo",
                HeaderText = "CVNo",
                DataPropertyName = nameof(CandidateDto.CVNo),
                FillWeight = 45
            });

            dgvSuitableCandidates.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colFullName",
                HeaderText = "Họ Và tên",
                DataPropertyName = nameof(CandidateDto.FullName),
                FillWeight = 135
            });

            dgvSuitableCandidates.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colEmail",
                HeaderText = "Email",
                DataPropertyName = nameof(CandidateDto.EmailAddress),
                FillWeight = 140
            });

            dgvSuitableCandidates.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colExperience",
                HeaderText = "Kinh nghiệm",
                DataPropertyName = nameof(CandidateDto.WorkExperienceYear),
                FillWeight = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dgvSuitableCandidates.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSalary",
                HeaderText = "Mức lương",
                DataPropertyName = nameof(CandidateDto.ExpectedSalary),
                FillWeight = 90,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "0.##",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
        }

        private void frmTimUngVien_Load(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _jobService == null)
            {
                return;
            }

            _jobs = _jobService.GetAllJobs();
            cboJob.DataSource = null;
            cboJob.DisplayMember = nameof(JobDto.JobTitle);
            cboJob.ValueMember = nameof(JobDto.JobId);
            cboJob.DataSource = _jobs.ToList();

            if (_jobs.Count == 0)
            {
                ClearJobInfo();
                MessageBox.Show("Hiện chưa có vị trí tuyển dụng nào trong cơ sở dữ liệu.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cboJob_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_jobService == null || cboJob.SelectedItem is not JobDto job)
            {
                ClearJobInfo();
                return;
            }

            _selectedJob = job;
            txtReqExperience.Text = job.RequiredExperience.ToString(CultureInfo.InvariantCulture);
            txtReqMaxSalary.Text = job.RequiredMaxSalary.ToString("0.##", CultureInfo.InvariantCulture);
            txtReqSkill.Text = job.RequiredSkillName;
            txtJobDescription.Text = job.JobDescription;

            _matchedCandidates = _jobService.GetSuitableCandidatesForJob(job.JobId);
            dgvSuitableCandidates.DataSource = null;
            dgvSuitableCandidates.DataSource = _matchedCandidates.ToList();

            lblMatchCount.Text = $"Tìm thấy: {_matchedCandidates.Count} ứng viên phù hợp";
            lblMatchCount.Left = dgvSuitableCandidates.Right - lblMatchCount.Width;
            btnExport.Enabled = _matchedCandidates.Count > 0;
        }

        private void ClearJobInfo()
        {
            _selectedJob = null;
            txtReqExperience.Clear();
            txtReqMaxSalary.Clear();
            txtReqSkill.Clear();
            txtJobDescription.Clear();
            _matchedCandidates = Array.Empty<CandidateDto>();
            dgvSuitableCandidates.DataSource = null;
            lblMatchCount.Text = "Tìm thấy: 0 ứng viên phù hợp";
            btnExport.Enabled = false;
        }

        private void btnExport_Click(object? sender, EventArgs e)
        {
            if (_exportService == null || _selectedJob == null || _matchedCandidates.Count == 0)
            {
                MessageBox.Show("Không có ứng viên phù hợp để xuất báo cáo.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var safeTitle = string.Concat(_selectedJob.JobTitle.Split(Path.GetInvalidFileNameChars())).Replace(" ", "_");
            using var sfd = new SaveFileDialog
            {
                Title = "Xuất danh sách ứng viên phù hợp",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV File (*.csv)|*.csv",
                FileName = $"UngVienPhuHop_{safeTitle}_{DateTime.Now:yyyyMMdd}"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            var ext = Path.GetExtension(sfd.FileName).ToLowerInvariant();
            var result = ext == ".csv"
                ? _exportService.ExportSuitableCandidatesToCsv(sfd.FileName, _selectedJob, _matchedCandidates)
                : _exportService.ExportSuitableCandidatesToExcel(sfd.FileName, _selectedJob, _matchedCandidates);

            MessageBox.Show(
                result.Message,
                result.Success ? "Xuất dữ liệu thành công" : "Lỗi xuất dữ liệu",
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
