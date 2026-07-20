# Static validation v1.7.1

- BUS có reference `System.Data`, `System.Data.DataSetExtensions`, `System.Xml`, `System.Xml.Linq`.
- DAO có `System.Xml`.
- UI dùng `ProjectReference` tới BUS và DTO.
- Phiên bản Assembly/VersionInfo đã tăng lên 1.7.1.
- Không thay đổi database hoặc Stored Procedure.
- Lỗi metadata BUS được xác định là lỗi dây chuyền từ lỗi compile BUS.
