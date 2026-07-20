USE ITAssetManagement;
GO
SET NOCOUNT ON;

SELECT
    DB_NAME() AS DatabaseName,
    (SELECT COUNT(*) FROM sys.tables WHERE schema_id = SCHEMA_ID(N'itam')) AS TableCount,
    (SELECT COUNT(*) FROM sys.procedures WHERE schema_id = SCHEMA_ID(N'itam')) AS ProcedureCount,
    (SELECT COUNT(*) FROM sys.views WHERE schema_id = SCHEMA_ID(N'itam')) AS ViewCount;

SELECT N'Tòa nhà' AS DanhMuc, COUNT(*) AS SoLuong FROM itam.ToaNha
UNION ALL SELECT N'Đơn vị', COUNT(*) FROM itam.DonVi
UNION ALL SELECT N'Phòng', COUNT(*) FROM itam.Phong
UNION ALL SELECT N'Nhân viên', COUNT(*) FROM itam.NhanVien
UNION ALL SELECT N'Thiết bị', COUNT(*) FROM itam.ThietBi
UNION ALL SELECT N'Checklist thiết bị', COUNT(*) FROM itam.ThietBiHangMucCauHinh;

EXEC itam.usp_System_Ping;
GO

SELECT COUNT(*) AS SoBangPhieu FROM sys.tables WHERE schema_id=SCHEMA_ID('itam') AND name IN('PhieuThietBi','PhieuThietBiChiTiet');
SELECT COUNT(*) AS SoStoredProcedurePhieu FROM sys.procedures WHERE schema_id=SCHEMA_ID('itam') AND name LIKE 'usp_PhieuThietBi%';
GO

IF COL_LENGTH(N'itam.ThietBi', N'SoSerial') IS NOT NULL
    THROW 50210, N'Cột itam.ThietBi.SoSerial vẫn còn tồn tại.', 1;
IF OBJECT_ID(N'itam.PhieuThietBiChiTiet', N'U') IS NOT NULL AND COL_LENGTH(N'itam.PhieuThietBiChiTiet', N'SoSerialSnapshot') IS NOT NULL
    THROW 50211, N'Cột itam.PhieuThietBiChiTiet.SoSerialSnapshot vẫn còn tồn tại.', 1;
SELECT N'Kiểm tra gộp Serial/ServiceTag thành công' AS KetQua;
GO

IF OBJECT_ID(N'itam.usp_GhiNhanViTri_FindDevice', N'P') IS NULL
    THROW 50220, N'Thiếu Stored Procedure itam.usp_GhiNhanViTri_FindDevice.', 1;
IF OBJECT_ID(N'itam.usp_GhiNhanViTri_Save', N'P') IS NULL
    THROW 50221, N'Thiếu Stored Procedure itam.usp_GhiNhanViTri_Save.', 1;
SELECT N'Kiểm tra chức năng ghi nhận vị trí v1.5.1 thành công' AS KetQua;
GO

IF OBJECT_ID(N'itam.usp_Dashboard_ThietBi', N'P') IS NULL
    THROW 50230, N'Thiếu Stored Procedure itam.usp_Dashboard_ThietBi.', 1;
SELECT N'Kiểm tra dashboard v1.8.0 thành công' AS KetQua;
GO

IF OBJECT_ID(N'itam.TepDinhKem',N'U') IS NULL
    THROW 50240,N'Thiếu bảng itam.TepDinhKem.',1;
IF OBJECT_ID(N'itam.usp_TepDinhKem_Search',N'P') IS NULL
    THROW 50241,N'Thiếu Stored Procedure tệp đính kèm.',1;
SELECT N'Kiểm tra FTP/tệp đính kèm v1.9.0 thành công' AS KetQua;
GO
