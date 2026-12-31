using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using CandidateManagement.BUS.DTOs;
using ClosedXML.Excel;

namespace CandidateManagement.BUS.Services;

public class ExportService : IExportService
{
    public OperationResult ExportSuitableCandidatesToExcel(string filePath, JobDto job, IReadOnlyList<CandidateDto> candidates)
    {
        try
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("UngVienPhuHop");

            // Title block
            ws.Cell("A1").Value = "DANH SÁCH ỨNG VIÊN PHÙ HỢP VỊ TRÍ TUYỂN DỤNG";
            ws.Range("A1:F1").Merge();
            ws.Cell("A1").Style.Font.Bold = true;
            ws.Cell("A1").Style.Font.FontSize = 14;
            ws.Cell("A1").Style.Font.FontColor = XLColor.FromHtml("#1B3A6B");
            ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Job info summary
            ws.Cell("A3").Value = "Vị trí ứng tuyển:";
            ws.Cell("B3").Value = job.JobTitle;
            ws.Cell("A4").Value = "Kỹ năng yêu cầu:";
            ws.Cell("B4").Value = job.RequiredSkillName;
            ws.Cell("A5").Value = "Kinh nghiệm tối thiểu:";
            ws.Cell("B5").Value = $"{job.RequiredExperience} năm";
            ws.Cell("D3").Value = "Mức lương tối đa:";
            ws.Cell("E3").Value = job.RequiredMaxSalary;
            ws.Cell("E3").Style.NumberFormat.Format = "#,##0.00";
            ws.Cell("D4").Value = "Tổng ứng viên phù hợp:";
            ws.Cell("E4").Value = candidates.Count;
            ws.Cell("D5").Value = "Ngày xuất báo cáo:";
            ws.Cell("E5").Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

            ws.Range("A3:A5").Style.Font.Bold = true;
            ws.Range("D3:D5").Style.Font.Bold = true;

            // Table headers
            int headerRow = 7;
            string[] headers = { "CVNo", "Họ và tên", "Email", "Kinh nghiệm (năm)", "Mức lương mong muốn", "Kỹ năng" };
            for (int col = 0; col < headers.Length; col++)
            {
                var cell = ws.Cell(headerRow, col + 1);
                cell.Value = headers[col];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1E56A0");
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            // Data rows
            int row = headerRow + 1;
            foreach (var c in candidates)
            {
                ws.Cell(row, 1).Value = c.CVNo;
                ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 2).Value = c.FullName;
                ws.Cell(row, 3).Value = c.EmailAddress;
                ws.Cell(row, 4).Value = c.WorkExperienceYear ?? 0;
                ws.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 5).Value = c.ExpectedSalary ?? 0m;
                ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(row, 6).Value = c.SkillNamesDisplay;

                var rowRange = ws.Range(row, 1, row, headers.Length);
                rowRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                rowRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                if ((row - headerRow) % 2 == 0)
                {
                    rowRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#F4F7FB");
                }

                row++;
            }

            ws.Columns().AdjustToContents();
            workbook.SaveAs(filePath);

            return OperationResult.Ok($"Đã xuất {candidates.Count} ứng viên phù hợp ra file Excel:\n{filePath}");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail($"Lỗi khi xuất file Excel: {ex.Message}");
        }
    }

    public OperationResult ExportSuitableCandidatesToCsv(string filePath, JobDto job, IReadOnlyList<CandidateDto> candidates)
    {
        try
        {
            var sb = new StringBuilder();
            sb.AppendLine($"\"Vị trí ứng tuyển:\",\"{EscapeCsv(job.JobTitle)}\"");
            sb.AppendLine($"\"Kỹ năng yêu cầu:\",\"{EscapeCsv(job.RequiredSkillName)}\"");
            sb.AppendLine($"\"Kinh nghiệm tối thiểu:\",\"{job.RequiredExperience} năm\"");
            sb.AppendLine($"\"Mức lương tối đa:\",\"{job.RequiredMaxSalary.ToString("0.##", CultureInfo.InvariantCulture)}\"");
            sb.AppendLine();
            sb.AppendLine("CVNo,Họ và tên,Email,Kinh nghiệm,Mức lương,Kỹ năng");

            foreach (var c in candidates)
            {
                var exp = c.WorkExperienceYear?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
                var salary = c.ExpectedSalary?.ToString("0.##", CultureInfo.InvariantCulture) ?? string.Empty;
                sb.AppendLine(
                    $"{c.CVNo},\"{EscapeCsv(c.FullName)}\",\"{EscapeCsv(c.EmailAddress)}\",{exp},{salary},\"{EscapeCsv(c.SkillNamesDisplay)}\"");
            }

            // UTF-8 with BOM so Excel opens Vietnamese cleanly
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            return OperationResult.Ok($"Đã xuất {candidates.Count} ứng viên phù hợp ra file CSV:\n{filePath}");
        }
        catch (Exception ex)
        {
            return OperationResult.Fail($"Lỗi khi xuất file CSV: {ex.Message}");
        }
    }

    private static string EscapeCsv(string value)
    {
        return (value ?? string.Empty).Replace("\"", "\"\"");
    }
}
