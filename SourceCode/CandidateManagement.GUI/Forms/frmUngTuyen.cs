using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CandidateManagement.BUS.DTOs;
using CandidateManagement.BUS.Services;

namespace CandidateManagement.GUI.Forms
{
    public partial class frmUngTuyen : Form
    {
        private readonly ICandidateService? _candidateService;
        private readonly ISkillService? _skillService;
        private readonly IJobService? _jobService;
        private readonly IExportService? _exportService;

        private IReadOnlyList<SkillDto> _allSkills = Array.Empty<SkillDto>();
        private IReadOnlyList<CandidateDto> _currentCandidates = Array.Empty<CandidateDto>();
        private int? _selectedCvNo;
        private bool _isBindingGrid;

        public frmUngTuyen()
        {
            InitializeComponent();
        }

        public frmUngTuyen(
            ICandidateService candidateService,
            ISkillService skillService,
            IJobService jobService,
            IExportService exportService) : this()
        {
            _candidateService = candidateService;
            _skillService = skillService;
            _jobService = jobService;
            _exportService = exportService;

            ConfigureGridColumns();
        }

    private void ConfigureGridColumns()
    {
        dgvCandidates.AutoGenerateColumns = false;
        dgvCandidates.Columns.Clear();

        dgvCandidates.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colCVNo",
            HeaderText = "CVNo",
            DataPropertyName = nameof(CandidateDto.CVNo),
            FillWeight = 62,
            MinimumWidth = 56
        });

        dgvCandidates.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colFullName",
            HeaderText = "FullName",
            DataPropertyName = nameof(CandidateDto.FullName),
            FillWeight = 135
        });

        dgvCandidates.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colEmailAddress",
            HeaderText = "EmailAddress",
            DataPropertyName = nameof(CandidateDto.EmailAddress),
            FillWeight = 140
        });

        dgvCandidates.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colWorkExperienceYear",
            HeaderText = "WorkExperienceYear",
            DataPropertyName = nameof(CandidateDto.WorkExperienceYear),
            FillWeight = 155,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });

        dgvCandidates.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colExpectedSalary",
            HeaderText = "ExpectedSalary",
            DataPropertyName = nameof(CandidateDto.ExpectedSalary),
            FillWeight = 120,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "0.##",
                Alignment = DataGridViewContentAlignment.MiddleRight
            }
        });
    }

    private void frmUngTuyen_Load(object? sender, EventArgs e)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || _candidateService == null || _skillService == null)
        {
            return;
        }

        try
        {
            LoadSkills();
            LoadCandidates(selectCvNo: null, selectFirstRowIfNull: true);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể kết nối cơ sở dữ liệu Candidates.\nVui lòng kiểm tra chuỗi kết nối trong appsettings.json và đảm bảo SQL Server đang chạy.\n\nChi tiết: {ex.Message}",
                "Lỗi kết nối cơ sở dữ liệu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void LoadSkills()
    {
        if (_skillService == null) return;
        _allSkills = _skillService.GetAllSkills();
        clbSkills.Items.Clear();
        foreach (var skill in _allSkills)
        {
            clbSkills.Items.Add(skill, false);
        }
    }

    private void LoadCandidates(int? selectCvNo = null, bool selectFirstRowIfNull = false)
    {
        if (_candidateService == null) return;
        _isBindingGrid = true;
        try
        {
            var keyword = txtSearch.Text.Trim();
            _currentCandidates = string.IsNullOrEmpty(keyword)
                ? _candidateService.GetAllCandidates()
                : _candidateService.SearchCandidates(keyword);

            dgvCandidates.DataSource = null;
            dgvCandidates.DataSource = _currentCandidates.ToList();
            dgvCandidates.ClearSelection();

            lblStatusCount.Text = $"Tổng số ứng viên: {_currentCandidates.Count}";
        }
        finally
        {
            _isBindingGrid = false;
        }

        if (selectCvNo.HasValue)
        {
            SelectRowByCvNo(selectCvNo.Value);
        }
        else if (selectFirstRowIfNull && dgvCandidates.Rows.Count > 0)
        {
            dgvCandidates.Rows[0].Selected = true;
            dgvCandidates.CurrentCell = dgvCandidates.Rows[0].Cells[0];
            BindCandidateToInputs((CandidateDto)dgvCandidates.Rows[0].DataBoundItem);
        }
        else
        {
            ClearInputs();
        }
    }

    private void SelectRowByCvNo(int cvNo)
    {
        foreach (DataGridViewRow row in dgvCandidates.Rows)
        {
            if (row.DataBoundItem is CandidateDto dto && dto.CVNo == cvNo)
            {
                row.Selected = true;
                dgvCandidates.CurrentCell = row.Cells[0];
                BindCandidateToInputs(dto);
                return;
            }
        }

        ClearInputs();
    }

    private void BindCandidateToInputs(CandidateDto candidate)
    {
        _selectedCvNo = candidate.CVNo;
        txtFullName.Text = candidate.FullName;
        txtEmail.Text = candidate.EmailAddress;
        txtExperience.Text = candidate.WorkExperienceYear?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        txtSalary.Text = candidate.ExpectedSalary.HasValue
            ? candidate.ExpectedSalary.Value.ToString("0.##", CultureInfo.InvariantCulture)
            : string.Empty;

        var candidateSkillSet = new HashSet<int>(candidate.SkillIds);
        for (int i = 0; i < clbSkills.Items.Count; i++)
        {
            if (clbSkills.Items[i] is SkillDto skill)
            {
                clbSkills.SetItemChecked(i, candidateSkillSet.Contains(skill.SkillNo));
            }
        }

        lblStatusMode.Text = $"Chế độ: Đang xem/chỉnh sửa ứng viên CVNo = {candidate.CVNo} ({candidate.FullName})";
    }

    private void ClearInputs()
    {
        _selectedCvNo = null;
        txtFullName.Clear();
        txtEmail.Clear();
        txtExperience.Clear();
        txtSalary.Clear();

        for (int i = 0; i < clbSkills.Items.Count; i++)
        {
            clbSkills.SetItemChecked(i, false);
        }

        dgvCandidates.ClearSelection();
        lblStatusMode.Text = "Chế độ: Thêm ứng viên mới (nhập thông tin và nhấn Cập Nhật)";
    }

    private void dgvCandidates_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBindingGrid) return;
        BindSelectedRow();
    }

    private void dgvCandidates_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_isBindingGrid || e.RowIndex < 0) return;
        BindSelectedRow();
    }

    private void BindSelectedRow()
    {
        var row = dgvCandidates.SelectedRows.Count > 0
            ? dgvCandidates.SelectedRows[0]
            : dgvCandidates.CurrentRow;

        if (row?.DataBoundItem is CandidateDto candidate)
        {
            BindCandidateToInputs(candidate);
        }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        int? expYears = null;
        if (!string.IsNullOrWhiteSpace(txtExperience.Text))
        {
            if (!int.TryParse(txtExperience.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedExp))
            {
                MessageBox.Show("Số năm kinh nghiệm phải là một số nguyên hợp lệ.", "Dữ liệu không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtExperience.Focus();
                return;
            }
            expYears = parsedExp;
        }

        decimal? salary = null;
        if (!string.IsNullOrWhiteSpace(txtSalary.Text))
        {
            var rawSalary = txtSalary.Text.Trim().Replace(",", "");
            if (!decimal.TryParse(rawSalary, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal parsedSalary))
            {
                MessageBox.Show("Mức lương mong muốn phải là một số hợp lệ.", "Dữ liệu không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSalary.Focus();
                return;
            }
            salary = parsedSalary;
        }

        var selectedSkillIds = new List<int>();
        foreach (var item in clbSkills.CheckedItems)
        {
            if (item is SkillDto skill)
            {
                selectedSkillIds.Add(skill.SkillNo);
            }
        }

        var request = new CandidateSaveRequest
        {
            CVNo = _selectedCvNo,
            FullName = txtFullName.Text,
            EmailAddress = txtEmail.Text,
            WorkExperienceYear = expYears,
            ExpectedSalary = salary,
            SkillIds = selectedSkillIds
        };

        var result = _candidateService!.SaveCandidate(request);
        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show(result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadCandidates(selectCvNo: result.Data?.CVNo);
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!_selectedCvNo.HasValue)
        {
            MessageBox.Show("Vui lòng chọn một ứng viên trong danh sách để xóa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Bạn có chắc chắn muốn xóa hồ sơ ứng viên '{txtFullName.Text}' (CVNo = {_selectedCvNo.Value})?\nCác kỹ năng liên kết với ứng viên này cũng sẽ bị xóa.",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        var result = _candidateService!.DeleteCandidate(_selectedCvNo.Value);
        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show(result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadCandidates(selectCvNo: null, selectFirstRowIfNull: true);
    }

    private void btnReset_Click(object? sender, EventArgs e)
    {
        ClearInputs();
        txtFullName.Focus();
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        LoadCandidates(selectCvNo: _selectedCvNo, selectFirstRowIfNull: false);
    }

    private void mnuTimUngVien_Click(object? sender, EventArgs e)
    {
        if (_jobService == null || _exportService == null) return;
        using var frm = new frmTimUngVien(_jobService, _exportService);
        frm.ShowDialog(this);
    }

    private void mnuQuanLyViecLam_Click(object? sender, EventArgs e)
    {
        if (_jobService == null || _skillService == null) return;
        using var frm = new frmQuanLyViecLam(_jobService, _skillService);
        frm.ShowDialog(this);
    }

    private void mnuThoat_Click(object? sender, EventArgs e)
    {
        Close();
    }
    }
}
