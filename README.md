# Quản lí ứng tuyển (ASM7.1)

Ứng dụng Windows Forms (.NET 8.0 + Entity Framework Core 8 + SQL Server) quản lý hồ sơ ứng viên và lọc ứng viên phù hợp theo vị trí tuyển dụng, được xây dựng theo **mô hình 3 lớp (3-Layer Architecture)** kết hợp **Repository Pattern** và **Unit of Work Pattern**.

## Cấu trúc thư mục

- `SourceCode/` – Mã nguồn đầy đủ của giải pháp `QuanLyUngTuyen.sln`:
  - `CandidateManagement.DAL/` – Data Access Layer (Entities, `CandidatesDbContext`, Generic & Specific Repositories, `UnitOfWork`, `UnitOfWorkFactory`).
  - `CandidateManagement.BUS/` – Business Logic Layer (DTOs, `CandidateService`, `SkillService`, `JobService`, `ExportService`).
  - `CandidateManagement.GUI/` – Presentation Layer WinForms (`frmUngTuyen`, `frmTimUngVien`, `frmQuanLyViecLam`, `appsettings.json`).
  - `Database/Candidates_Full.sql` – Script SQL khởi tạo cơ sở dữ liệu `Candidates` kèm dữ liệu mẫu.
- `BaoCao_ASM7_1_QuanLyUngTuyen.docx` – Báo cáo chi tiết kết quả thực hiện (kèm hình ảnh giao diện thực tế), tự đánh giá và các công cụ sử dụng.

## Hướng dẫn chạy dự án

1. Chạy `SourceCode/Database/Candidates_Full.sql` trên SQL Server (`.\SQLEXPRESS`) để tạo cơ sở dữ liệu `Candidates`.
2. Kiểm tra chuỗi kết nối trong `SourceCode/CandidateManagement.GUI/appsettings.json`.
3. Mở `SourceCode/QuanLyUngTuyen.sln` bằng Visual Studio 2022/2026 và nhấn **F5** (hoặc chạy `dotnet run --project SourceCode/CandidateManagement.GUI`).
