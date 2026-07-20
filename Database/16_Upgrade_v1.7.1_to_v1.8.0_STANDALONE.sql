USE [ITAssetManagement];
GO

SET NOCOUNT ON;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'itam.CauHinhBaoTri') AND name = N'IX_itam_CauHinhBaoTri_NgayKeTiep')
    CREATE INDEX IX_itam_CauHinhBaoTri_NgayKeTiep ON itam.CauHinhBaoTri(IsActive, NgayBaoTriKeTiep) INCLUDE(ThietBiID, NhacTruocNgay);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'itam.BaoTriThietBi') AND name = N'IX_itam_BaoTriThietBi_ThietBiNgay')
    CREATE INDEX IX_itam_BaoTriThietBi_ThietBiNgay ON itam.BaoTriThietBi(ThietBiID, NgayBaoTri DESC) INCLUDE(TrangThaiPhieu, SoPhieu);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'itam.SuCoThietBi') AND name = N'IX_itam_SuCoThietBi_ThietBiNgay')
    CREATE INDEX IX_itam_SuCoThietBi_ThietBiNgay ON itam.SuCoThietBi(ThietBiID, NgaySuCo DESC) INCLUDE(TrangThaiPhieu, SoPhieu);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'itam.ThanhLyThietBi') AND name = N'IX_itam_ThanhLyThietBi_ThietBiNgay')
    CREATE INDEX IX_itam_ThanhLyThietBi_ThietBiNgay ON itam.ThanhLyThietBi(ThietBiID, NgayDeXuat DESC) INCLUDE(TrangThaiPhieu, SoPhieu);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'itam.PhieuGhiNhanViTriChiTiet') AND name = N'IX_itam_GhiNhanViTriChiTiet_ThietBi')
    CREATE INDEX IX_itam_GhiNhanViTriChiTiet_ThietBi ON itam.PhieuGhiNhanViTriChiTiet(ThietBiID, PhieuGhiNhanID);
GO

CREATE OR ALTER PROCEDURE itam.usp_Dashboard_ThietBi
    @TuNgay DATE = NULL,
    @DenNgay DATE = NULL,
    @DonViID INT = NULL,
    @ToaNhaID INT = NULL,
    @ChungLoaiID INT = NULL,
    @TrangThaiID SMALLINT = NULL,
    @BaoTriBucket VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @DenNgay = ISNULL(@DenNgay, CONVERT(DATE, GETDATE()));
    SET @TuNgay = ISNULL(
        @TuNgay,
        DATEADD(MONTH, -11, DATEFROMPARTS(YEAR(@DenNgay), MONTH(@DenNgay), 1))
    );
    SET @BaoTriBucket = NULLIF(UPPER(LTRIM(RTRIM(@BaoTriBucket))), '');

    IF @TuNgay > @DenNgay
        THROW 51000, N'Từ ngày không được lớn hơn đến ngày.', 1;

    ;WITH DeviceBase AS
    (
        SELECT
            tb.ThietBiID,
            tb.MaThietBi,
            tb.TenThietBi,
            tb.ServiceTag,
            tb.ChungLoaiID,
            cl.MaChungLoai,
            cl.TenChungLoai,
            tb.TrangThaiID,
            tt.MaTrangThai,
            tt.TenTrangThai,
            tb.TinhTrangID,
            ISNULL(ttr.TenTinhTrang, N'') AS TenTinhTrang,
            tb.DonViHienTaiID AS DonViID,
            ISNULL(dv.MaDonVi, '') AS MaDonVi,
            ISNULL(dv.TenDonVi, N'Chưa phân khoa/phòng') AS TenDonVi,
            tb.PhongHienTaiID AS PhongID,
            ISNULL(p.TenPhong, N'Chưa xác định') AS TenPhong,
            p.ToaNhaID,
            ISNULL(tn.TenToaNha, N'Chưa xác định') AS TenToaNha,
            tb.NhanVienHienTaiID,
            ISNULL(nv.HoTen, N'Chưa phân người dùng') AS HoTen,
            tb.ViTriHienTaiText,
            tb.NgayNhapKho,
            tb.NgayHetBaoHanh,
            cb.CauHinhBaoTriID,
            cb.NgayBaoTriKeTiep,
            CASE
                WHEN cb.CauHinhBaoTriID IS NULL OR cb.IsActive = 0 THEN 'NO_PLAN'
                WHEN cb.NgayBaoTriKeTiep < CONVERT(DATE, GETDATE()) THEN 'OVERDUE'
                WHEN cb.NgayBaoTriKeTiep <= DATEADD(DAY, 7, CONVERT(DATE, GETDATE())) THEN 'DUE_7'
                WHEN cb.NgayBaoTriKeTiep <= DATEADD(DAY, 30, CONVERT(DATE, GETDATE())) THEN 'DUE_30'
                ELSE 'LATER'
            END AS BaoTriBucket
        FROM itam.ThietBi AS tb
        INNER JOIN itam.ChungLoaiThietBi AS cl
            ON cl.ChungLoaiID = tb.ChungLoaiID
        INNER JOIN itam.TrangThaiThietBi AS tt
            ON tt.TrangThaiID = tb.TrangThaiID
        LEFT JOIN itam.TinhTrangThietBi AS ttr
            ON ttr.TinhTrangID = tb.TinhTrangID
        LEFT JOIN itam.DonVi AS dv
            ON dv.DonViID = tb.DonViHienTaiID
        LEFT JOIN itam.Phong AS p
            ON p.PhongID = tb.PhongHienTaiID
        LEFT JOIN itam.ToaNha AS tn
            ON tn.ToaNhaID = p.ToaNhaID
        LEFT JOIN itam.NhanVien AS nv
            ON nv.NhanVienID = tb.NhanVienHienTaiID
        LEFT JOIN itam.CauHinhBaoTri AS cb
            ON cb.ThietBiID = tb.ThietBiID
           AND cb.IsActive = 1
        WHERE tb.IsActive = 1
          AND (@DonViID IS NULL OR (@DonViID = 0 AND tb.DonViHienTaiID IS NULL) OR tb.DonViHienTaiID = @DonViID)
          AND (@ToaNhaID IS NULL OR p.ToaNhaID = @ToaNhaID)
          AND (@ChungLoaiID IS NULL OR tb.ChungLoaiID = @ChungLoaiID)
          AND (@TrangThaiID IS NULL OR tb.TrangThaiID = @TrangThaiID)
    )
    SELECT *
    INTO #FilteredDevice
    FROM DeviceBase
    WHERE @BaoTriBucket IS NULL OR BaoTriBucket = @BaoTriBucket;

    CREATE UNIQUE CLUSTERED INDEX IX_Dashboard_FilteredDevice
        ON #FilteredDevice(ThietBiID);

    /* 0. KPI */
    SELECT
        COUNT_BIG(*) AS TongThietBi,
        ISNULL(SUM(CASE WHEN MaTrangThai = 'IN_USE' THEN 1 ELSE 0 END), 0) AS DangSuDung,
        ISNULL(SUM(CASE WHEN MaTrangThai = 'STOCK' THEN 1 ELSE 0 END), 0) AS TonKho,
        ISNULL(SUM(CASE WHEN MaTrangThai IN ('MAINTENANCE', 'REPAIR') THEN 1 ELSE 0 END), 0) AS DangBaoTriSuaChua,
        ISNULL(SUM(CASE WHEN DonViID IS NULL OR PhongID IS NULL OR NhanVienHienTaiID IS NULL THEN 1 ELSE 0 END), 0) AS ChuaDuViTri,
        ISNULL(SUM(CASE WHEN NgayHetBaoHanh IS NOT NULL AND NgayHetBaoHanh <= DATEADD(DAY, 30, CONVERT(DATE, GETDATE())) THEN 1 ELSE 0 END), 0) AS BaoHanhCanhBao,
        ISNULL(SUM(CASE WHEN BaoTriBucket = 'OVERDUE' THEN 1 ELSE 0 END), 0) AS QuaHanBaoTri,
        (
            SELECT COUNT_BIG(*)
            FROM itam.SuCoThietBi AS sc
            INNER JOIN #FilteredDevice AS fd
                ON fd.ThietBiID = sc.ThietBiID
            WHERE sc.TrangThaiPhieu = 'NEW'
        ) AS SuCoMoi
    FROM #FilteredDevice;

    /* 1. Theo trạng thái */
    SELECT
        TrangThaiID,
        MaTrangThai,
        TenTrangThai,
        COUNT_BIG(*) AS SoLuong,
        CAST(COUNT_BIG(*) * 100.0 / NULLIF((SELECT COUNT_BIG(*) FROM #FilteredDevice), 0) AS DECIMAL(7, 2)) AS TyLe
    FROM #FilteredDevice
    GROUP BY TrangThaiID, MaTrangThai, TenTrangThai
    ORDER BY SoLuong DESC, TenTrangThai;

    /* 2. Theo chủng loại */
    SELECT
        ChungLoaiID,
        MaChungLoai,
        TenChungLoai,
        COUNT_BIG(*) AS SoLuong,
        CAST(COUNT_BIG(*) * 100.0 / NULLIF((SELECT COUNT_BIG(*) FROM #FilteredDevice), 0) AS DECIMAL(7, 2)) AS TyLe
    FROM #FilteredDevice
    GROUP BY ChungLoaiID, MaChungLoai, TenChungLoai
    ORDER BY SoLuong DESC, TenChungLoai;

    /* 3. Top khoa/phòng */
    SELECT TOP (15)
        ISNULL(DonViID, 0) AS DonViID,
        MaDonVi,
        TenDonVi,
        COUNT_BIG(*) AS SoLuong,
        ISNULL(SUM(CASE WHEN MaTrangThai = 'IN_USE' THEN 1 ELSE 0 END), 0) AS DangSuDung,
        ISNULL(SUM(CASE WHEN MaTrangThai IN ('MAINTENANCE', 'REPAIR') THEN 1 ELSE 0 END), 0) AS CanXuLy
    FROM #FilteredDevice
    GROUP BY DonViID, MaDonVi, TenDonVi
    ORDER BY SoLuong DESC, TenDonVi;

    /* Tập hoạt động đã lọc theo thiết bị và thời gian */
    CREATE TABLE #Activity
    (
        ActivityKey NVARCHAR(80) NOT NULL,
        ActivityDate DATETIME2(0) NOT NULL,
        ActivityType VARCHAR(30) NOT NULL,
        SoPhieu NVARCHAR(30) NULL,
        TrangThaiPhieu VARCHAR(20) NULL,
        NguoiLienQuan NVARCHAR(255) NULL,
        SoLuongThietBi BIGINT NOT NULL
    );

    INSERT INTO #Activity(ActivityKey, ActivityDate, ActivityType, SoPhieu, TrangThaiPhieu, NguoiLienQuan, SoLuongThietBi)
    SELECT
        N'PTB-' + CONVERT(NVARCHAR(30), p.PhieuID),
        p.NgayPhieu,
        p.LoaiPhieu,
        p.SoPhieu,
        p.TrangThaiPhieu,
        ISNULL(nv.HoTen, N''),
        COUNT_BIG(DISTINCT d.ThietBiID)
    FROM itam.PhieuThietBi AS p
    INNER JOIN itam.PhieuThietBiChiTiet AS d
        ON d.PhieuID = p.PhieuID
    INNER JOIN #FilteredDevice AS fd
        ON fd.ThietBiID = d.ThietBiID
    LEFT JOIN itam.NhanVien AS nv
        ON nv.NhanVienID = p.NguoiSuDungID
    WHERE p.NgayPhieu >= @TuNgay
      AND p.NgayPhieu < DATEADD(DAY, 1, @DenNgay)
    GROUP BY p.PhieuID, p.NgayPhieu, p.LoaiPhieu, p.SoPhieu, p.TrangThaiPhieu, nv.HoTen;

    INSERT INTO #Activity(ActivityKey, ActivityDate, ActivityType, SoPhieu, TrangThaiPhieu, NguoiLienQuan, SoLuongThietBi)
    SELECT
        N'GNVT-' + CONVERT(NVARCHAR(30), g.PhieuGhiNhanID),
        g.NgayGhiNhan,
        'GHI_NHAN_VI_TRI',
        g.SoPhieu,
        g.TrangThaiPhieu,
        ISNULL(nv.HoTen, N''),
        COUNT_BIG(DISTINCT d.ThietBiID)
    FROM itam.PhieuGhiNhanViTri AS g
    INNER JOIN itam.PhieuGhiNhanViTriChiTiet AS d
        ON d.PhieuGhiNhanID = g.PhieuGhiNhanID
    INNER JOIN #FilteredDevice AS fd
        ON fd.ThietBiID = d.ThietBiID
    LEFT JOIN itam.NhanVien AS nv
        ON nv.NhanVienID = g.NhanVienGhiNhanID
    WHERE g.NgayGhiNhan >= @TuNgay
      AND g.NgayGhiNhan < DATEADD(DAY, 1, @DenNgay)
    GROUP BY g.PhieuGhiNhanID, g.NgayGhiNhan, g.SoPhieu, g.TrangThaiPhieu, nv.HoTen;

    INSERT INTO #Activity(ActivityKey, ActivityDate, ActivityType, SoPhieu, TrangThaiPhieu, NguoiLienQuan, SoLuongThietBi)
    SELECT
        N'BT-' + CONVERT(NVARCHAR(30), b.BaoTriID),
        b.NgayBaoTri,
        'BAO_TRI',
        b.SoPhieu,
        b.TrangThaiPhieu,
        ISNULL(nv.HoTen, N''),
        1
    FROM itam.BaoTriThietBi AS b
    INNER JOIN #FilteredDevice AS fd
        ON fd.ThietBiID = b.ThietBiID
    LEFT JOIN itam.NhanVien AS nv
        ON nv.NhanVienID = b.NhanVienBaoTriID
    WHERE b.NgayBaoTri >= @TuNgay
      AND b.NgayBaoTri < DATEADD(DAY, 1, @DenNgay);

    INSERT INTO #Activity(ActivityKey, ActivityDate, ActivityType, SoPhieu, TrangThaiPhieu, NguoiLienQuan, SoLuongThietBi)
    SELECT
        N'SC-' + CONVERT(NVARCHAR(30), s.SuCoID),
        s.NgaySuCo,
        'SU_CO',
        s.SoPhieu,
        s.TrangThaiPhieu,
        ISNULL(nv.HoTen, N''),
        1
    FROM itam.SuCoThietBi AS s
    INNER JOIN #FilteredDevice AS fd
        ON fd.ThietBiID = s.ThietBiID
    LEFT JOIN itam.NhanVien AS nv
        ON nv.NhanVienID = COALESCE(s.NhanVienTiepNhanID, s.NguoiBaoID)
    WHERE s.NgaySuCo >= @TuNgay
      AND s.NgaySuCo < DATEADD(DAY, 1, @DenNgay);

    INSERT INTO #Activity(ActivityKey, ActivityDate, ActivityType, SoPhieu, TrangThaiPhieu, NguoiLienQuan, SoLuongThietBi)
    SELECT
        N'TL-' + CONVERT(NVARCHAR(30), l.ThanhLyID),
        l.NgayDeXuat,
        'THANH_LY',
        l.SoPhieu,
        l.TrangThaiPhieu,
        ISNULL(nv.HoTen, N''),
        1
    FROM itam.ThanhLyThietBi AS l
    INNER JOIN #FilteredDevice AS fd
        ON fd.ThietBiID = l.ThietBiID
    LEFT JOIN itam.NhanVien AS nv
        ON nv.NhanVienID = l.NhanVienDeXuatID
    WHERE l.NgayDeXuat >= @TuNgay
      AND l.NgayDeXuat < DATEADD(DAY, 1, @DenNgay);

    /* 4. Xu hướng theo tháng */
    ;WITH MonthNumbers AS
    (
        SELECT TOP (DATEDIFF(MONTH, DATEFROMPARTS(YEAR(@TuNgay), MONTH(@TuNgay), 1), DATEFROMPARTS(YEAR(@DenNgay), MONTH(@DenNgay), 1)) + 1)
            ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1 AS N
        FROM sys.all_objects AS a
        CROSS JOIN sys.all_objects AS b
    ),
    Months AS
    (
        SELECT DATEADD(MONTH, N, DATEFROMPARTS(YEAR(@TuNgay), MONTH(@TuNgay), 1)) AS Thang
        FROM MonthNumbers
    )
    SELECT
        m.Thang,
        RIGHT('0' + CONVERT(VARCHAR(2), MONTH(m.Thang)), 2) + '/' + CONVERT(VARCHAR(4), YEAR(m.Thang)) AS ThangHienThi,
        ISNULL(SUM(CASE WHEN a.ActivityType = 'CAP_PHAT' THEN 1 ELSE 0 END), 0) AS CapPhat,
        ISNULL(SUM(CASE WHEN a.ActivityType = 'THU_HOI' THEN 1 ELSE 0 END), 0) AS ThuHoi,
        ISNULL(SUM(CASE WHEN a.ActivityType = 'GHI_NHAN_VI_TRI' THEN 1 ELSE 0 END), 0) AS GhiNhanViTri,
        ISNULL(SUM(CASE WHEN a.ActivityType = 'BAO_TRI' THEN 1 ELSE 0 END), 0) AS BaoTri,
        ISNULL(SUM(CASE WHEN a.ActivityType = 'SU_CO' THEN 1 ELSE 0 END), 0) AS SuCo,
        ISNULL(SUM(CASE WHEN a.ActivityType = 'THANH_LY' THEN 1 ELSE 0 END), 0) AS ThanhLy
    FROM Months AS m
    LEFT JOIN #Activity AS a
        ON a.ActivityDate >= m.Thang
       AND a.ActivityDate < DATEADD(MONTH, 1, m.Thang)
    GROUP BY m.Thang
    ORDER BY m.Thang;

    /* 5. Phân nhóm lịch bảo trì */
    ;WITH Buckets AS
    (
        SELECT 1 AS ThuTu, 'OVERDUE' AS MaBucket, N'Quá hạn' AS TenBucket
        UNION ALL SELECT 2, 'DUE_7', N'Trong 7 ngày'
        UNION ALL SELECT 3, 'DUE_30', N'Trong 30 ngày'
        UNION ALL SELECT 4, 'LATER', N'Trên 30 ngày'
        UNION ALL SELECT 5, 'NO_PLAN', N'Chưa cấu hình'
    )
    SELECT
        b.MaBucket,
        b.TenBucket,
        COUNT_BIG(fd.ThietBiID) AS SoLuong
    FROM Buckets AS b
    LEFT JOIN #FilteredDevice AS fd
        ON fd.BaoTriBucket = b.MaBucket
    GROUP BY b.ThuTu, b.MaBucket, b.TenBucket
    ORDER BY b.ThuTu;

    /* 6. Chi tiết thiết bị và chỉ báo rủi ro */
    SELECT
        fd.ThietBiID,
        fd.MaThietBi,
        fd.TenThietBi,
        fd.ServiceTag,
        fd.TenChungLoai,
        fd.TenTrangThai,
        fd.TenTinhTrang,
        fd.TenDonVi,
        fd.TenToaNha,
        fd.TenPhong,
        fd.HoTen,
        fd.ViTriHienTaiText,
        fd.NgayNhapKho,
        fd.NgayHetBaoHanh,
        fd.NgayBaoTriKeTiep,
        ISNULL(sc.SoSuCo12Thang, 0) AS SoSuCo12Thang,
        CASE
            WHEN fd.BaoTriBucket = 'OVERDUE' THEN N'Quá hạn bảo trì'
            WHEN fd.MaTrangThai IN ('MAINTENANCE', 'REPAIR') THEN N'Đang bảo trì/sửa chữa'
            WHEN fd.NgayHetBaoHanh IS NOT NULL AND fd.NgayHetBaoHanh < CONVERT(DATE, GETDATE()) THEN N'Hết bảo hành'
            WHEN fd.NgayHetBaoHanh IS NOT NULL AND fd.NgayHetBaoHanh <= DATEADD(DAY, 30, CONVERT(DATE, GETDATE())) THEN N'Sắp hết bảo hành'
            WHEN fd.DonViID IS NULL OR fd.PhongID IS NULL OR fd.NhanVienHienTaiID IS NULL THEN N'Chưa đủ vị trí/người dùng'
            WHEN ISNULL(sc.SoSuCo12Thang, 0) > 0 THEN N'Có sự cố trong 12 tháng'
            ELSE N'Bình thường'
        END AS CanhBao
    FROM #FilteredDevice AS fd
    OUTER APPLY
    (
        SELECT COUNT_BIG(*) AS SoSuCo12Thang
        FROM itam.SuCoThietBi AS s
        WHERE s.ThietBiID = fd.ThietBiID
          AND s.NgaySuCo >= DATEADD(MONTH, -12, CONVERT(DATE, GETDATE()))
    ) AS sc
    ORDER BY
        CASE
            WHEN fd.BaoTriBucket = 'OVERDUE' THEN 1
            WHEN fd.MaTrangThai IN ('MAINTENANCE', 'REPAIR') THEN 2
            WHEN fd.NgayHetBaoHanh IS NOT NULL AND fd.NgayHetBaoHanh <= DATEADD(DAY, 30, CONVERT(DATE, GETDATE())) THEN 3
            WHEN fd.DonViID IS NULL OR fd.PhongID IS NULL OR fd.NhanVienHienTaiID IS NULL THEN 4
            WHEN ISNULL(sc.SoSuCo12Thang, 0) > 0 THEN 5
            ELSE 9
        END,
        fd.MaThietBi;

    /* 7. Hoạt động gần nhất trong khoảng thời gian */
    SELECT TOP (50)
        SoPhieu,
        ActivityType AS LoaiPhieu,
        ActivityDate AS NgayPhieu,
        TrangThaiPhieu,
        NguoiLienQuan,
        SoLuongThietBi
    FROM #Activity
    ORDER BY ActivityDate DESC, ActivityKey DESC;
END;
GO

PRINT N'Nâng cấp dashboard từ v1.7.1 lên v1.8.0 hoàn tất.';
GO
