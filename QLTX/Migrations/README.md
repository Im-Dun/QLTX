# Migrations

Thư mục `Migrations` chỉ nên chứa các file migration do EF Core sinh ra.

File `20260114093434_Test.cs` trước đó chứa code controller của dự án khác (QLSV) và đã được xóa để tránh nhầm lẫn.

Để tạo migration cho dự án QLTX:

```powershell
cd QLTX

dotnet ef migrations add InitialCreate

dotnet ef database update
```
