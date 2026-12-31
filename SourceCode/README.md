# ASM7.1 - Quản lý thông tin ứng tuyển (Candidate Management)

## Kiến trúc dự án (3-Layer Architecture + Repository + Unit of Work)

- **`CandidateManagement.DAL` (Data Access Layer)**:
  - `Entities/`: `Candidate`, `Skill`, `CandidateSkill`, `Job`.
  - `Data/CandidatesDbContext.cs`: Entity Framework Core 8 DbContext cấu hình ánh xạ bảng, khóa chính tổ hợp `(CVNo, SkillNo)`, chỉ mục duy nhất và khóa ngoại `ON DELETE CASCADE`.
  - `Repositories/`: `IGenericRepository<T>`, `GenericRepository<T>`, `ICandidateRepository`, `CandidateRepository`, `ISkillRepository`, `SkillRepository`, `IJobRepository`, `JobRepository`, `IUnitOfWork`, `UnitOfWork`, `UnitOfWorkFactory`.
- **`CandidateManagement.BUS` (Business Logic Layer)**:
  - `DTOs/`: `CandidateDto`, `CandidateSaveRequest`, `SkillDto`, `JobDto`, `JobSaveRequest`, `OperationResult`.
  - `Services/`: `CandidateService`, `SkillService`, `JobService`, `ExportService` (xuất danh sách ứng viên phù hợp ra Excel `.xlsx` bằng ClosedXML hoặc `.csv` UTF-8 BOM).
- **`CandidateManagement.GUI` (Presentation Layer - WinForms .NET 8)**:
  - `Forms/frmUngTuyen`: Hiển thị danh sách ứng viên, tự động tick đúng kỹ năng của ứng viên trên `CheckedListBox`, thêm/cập nhật/xóa hồ sơ ứng viên, tìm kiếm nhanh.
  - `Forms/frmTimUngVien` (`Chức năng -> Tìm ứng viên phù hợp`, phím tắt `Ctrl+F`): Chọn vị trí tuyển dụng, xem yêu cầu kinh nghiệm/lương/kỹ năng, lọc các ứng viên thỏa điều kiện và xuất file Excel/CSV.
  - `Forms/frmQuanLyViecLam` (`Chức năng -> Quản lý vị trí tuyển dụng`, phím tắt `Ctrl+J`): Thêm/sửa/xóa vị trí tuyển dụng.

## Hướng dẫn cài đặt và chạy ứng dụng

1. Chạy file `Database/Candidates_Full.sql` trong SQL Server Management Studio (SSMS) hoặc `sqlcmd` để tạo cơ sở dữ liệu `Candidates` kèm dữ liệu mẫu.
2. Kiểm tra chuỗi kết nối trong `CandidateManagement.GUI/appsettings.json` (mặc định kết nối tới `.\SQLEXPRESS`, cơ sở dữ liệu `Candidates`).
3. Mở `QuanLyUngTuyen.sln` bằng Visual Studio 2022/2026 (hoặc chạy `dotnet build` & `dotnet run --project CandidateManagement.GUI`).
