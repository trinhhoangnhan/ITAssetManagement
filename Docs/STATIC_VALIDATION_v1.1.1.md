# Static validation — v1.1.1

- Project UI imports `Build/DevExpress.WinForms23.2.targets`.
- Có reference `DevExpress.Printing.v23.2.Core` với HintPath đúng tên file.
- Tám reference DevExpress trực tiếp được quản lý tập trung.
- Tám file DLL được kiểm tra tự động trước `ResolveReferences`.
- Có kiểm tra ngoại tuyến tên assembly, nhánh phiên bản 23.2, service patch và dependency.
- Không thay đổi schema database hoặc stored procedure so với v1.1.0.
- XML của tất cả `.csproj`, `.props`, `.targets`, `.config` đã được kiểm tra cú pháp.

Môi trường tạo bản vá không có bộ DLL DevExpress có bản quyền, vì vậy việc đọc assembly version và Rebuild thực tế phải chạy trên máy phát triển bằng `tools/verify_devexpress_references.cmd` và Visual Studio.
