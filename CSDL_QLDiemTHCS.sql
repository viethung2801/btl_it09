-- =========================================================================
-- BÀI TẬP LỚN: MÔN LẬP TRÌNH HƯỚNG SỰ KIỆN - IT09.064
-- ĐỀ 02: CHƯƠNG TRÌNH QUẢN LÝ ĐIỂM HỌC TẬP CHO HỌC SINH THCS (CẤP 2)
-- KỊCH BẢN TẠO CƠ SỞ DỮ LIỆU VÀ CÁC STORED PROCEDURES
-- =========================================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'QL_DiemTHCS')
BEGIN
    CREATE DATABASE QL_DiemTHCS;
END
GO

USE QL_DiemTHCS;
GO

-- =========================================================================
-- 1. XÓA CÁC BẢNG NẾU ĐÃ TỒN TẠI (THEO THỨ TỰ RÀNG BUỘC KHÓA NGOẠI)
-- =========================================================================
IF OBJECT_ID(N'tblHanhKiemXepLoai', N'U') IS NOT NULL DROP TABLE tblHanhKiemXepLoai;
IF OBJECT_ID(N'tblDiem', N'U') IS NOT NULL DROP TABLE tblDiem;
IF OBJECT_ID(N'tblChuongTrinhHoc', N'U') IS NOT NULL DROP TABLE tblChuongTrinhHoc;
IF OBJECT_ID(N'tblLoaidiem', N'U') IS NOT NULL DROP TABLE tblLoaidiem;
IF OBJECT_ID(N'tblHocsinh', N'U') IS NOT NULL DROP TABLE tblHocsinh;
IF OBJECT_ID(N'tblLophoc', N'U') IS NOT NULL DROP TABLE tblLophoc;
IF OBJECT_ID(N'tblMonhoc', N'U') IS NOT NULL DROP TABLE tblMonhoc;
IF OBJECT_ID(N'tblNhommonhoc', N'U') IS NOT NULL DROP TABLE tblNhommonhoc;
GO

-- =========================================================================
-- 2. TẠO CÁC BẢNG DỮ LIỆU (KHÔNG TIỀN TỐ, KHÔNG CHECK CONSTRAINT, KHÔNG CASCADE)
-- =========================================================================

-- Bảng 1: Nhóm môn học
CREATE TABLE tblNhommonhoc (
    MaNhomMon   VARCHAR(10)   NOT NULL,
    TenNhomMon  NVARCHAR(100) NOT NULL,
    GhiChu      NVARCHAR(255) NULL,
    CONSTRAINT PK_tblNhommonhoc PRIMARY KEY (MaNhomMon)
);
GO

-- Bảng 2: Môn học (Không check constraint)
CREATE TABLE tblMonhoc (
    MaMonHoc    VARCHAR(10)   NOT NULL,
    TenMonHoc   NVARCHAR(100) NOT NULL,
    MaNhomMon   VARCHAR(10)   NOT NULL,
    CONSTRAINT PK_tblMonhoc PRIMARY KEY (MaMonHoc),
    CONSTRAINT FK_tblMonhoc_NhomMon FOREIGN KEY (MaNhomMon) REFERENCES tblNhommonhoc(MaNhomMon)
);
GO

-- Bảng 3: Chương trình học theo khối và năm học
CREATE TABLE tblChuongTrinhHoc (
    MaMonHoc    VARCHAR(10) NOT NULL,
    KhoiLop     INT         NOT NULL,
    NamHoc      VARCHAR(20) NOT NULL,
    CONSTRAINT PK_tblChuongTrinhHoc PRIMARY KEY (MaMonHoc, KhoiLop, NamHoc),
    CONSTRAINT FK_tblChuongTrinhHoc_MonHoc FOREIGN KEY (MaMonHoc) REFERENCES tblMonhoc(MaMonHoc)
);
GO

-- Bảng 4: Lớp học (Không check constraint)
CREATE TABLE tblLophoc (
    MaLop       VARCHAR(10)   NOT NULL,
    TenLop      NVARCHAR(50)  NOT NULL,
    KhoiLop     INT           NOT NULL,
    NamHoc      VARCHAR(20)   NOT NULL,
    GVCN        NVARCHAR(100) NULL,
    CONSTRAINT PK_tblLophoc PRIMARY KEY (MaLop)
);
GO

-- Bảng 5: Học sinh
CREATE TABLE tblHocsinh (
    MaHocSinh   VARCHAR(15)   NOT NULL,
    HoTen       NVARCHAR(100) NOT NULL,
    NgaySinh    DATETIME      NOT NULL,
    GioiTinh    BIT           NOT NULL CONSTRAINT DF_tblHocsinh_GioiTinh DEFAULT (1),
    DiaChi      NVARCHAR(255) NULL,
    DienThoai   VARCHAR(15)   NULL,
    MaLop       VARCHAR(10)   NOT NULL,
    CONSTRAINT PK_tblHocsinh PRIMARY KEY (MaHocSinh),
    CONSTRAINT FK_tblHocsinh_Lop FOREIGN KEY (MaLop) REFERENCES tblLophoc(MaLop)
);
GO

-- Bảng 6: Loại điểm (Không check constraint)
CREATE TABLE tblLoaidiem (
    MaLoaiDiem  VARCHAR(10)   NOT NULL,
    TenLoaiDiem NVARCHAR(50)  NOT NULL,
    HeSo        FLOAT         NOT NULL,
    CONSTRAINT PK_tblLoaidiem PRIMARY KEY (MaLoaiDiem)
);
GO

-- Bảng 7: Điểm kiểm tra, thi (Không check constraint, Không cascade)
CREATE TABLE tblDiem (
    MaDiem      INT IDENTITY(1,1) NOT NULL,
    MaHocSinh   VARCHAR(15)   NOT NULL,
    MaMonHoc    VARCHAR(10)   NOT NULL,
    MaLoaiDiem  VARCHAR(10)   NOT NULL,
    HocKy       INT           NOT NULL,
    NamHoc      VARCHAR(20)   NOT NULL,
    DiemSo      FLOAT         NOT NULL,
    NgayKiemTra DATETIME      NULL CONSTRAINT DF_tblDiem_NgayKiemTra DEFAULT (GETDATE()),
    CONSTRAINT PK_tblDiem PRIMARY KEY (MaDiem),
    CONSTRAINT FK_tblDiem_HocSinh FOREIGN KEY (MaHocSinh) REFERENCES tblHocsinh(MaHocSinh),
    CONSTRAINT FK_tblDiem_MonHoc FOREIGN KEY (MaMonHoc) REFERENCES tblMonhoc(MaMonHoc),
    CONSTRAINT FK_tblDiem_LoaiDiem FOREIGN KEY (MaLoaiDiem) REFERENCES tblLoaidiem(MaLoaiDiem)
);
GO

-- Bảng 8: Hạnh kiểm & Tổng kết xếp loại cuối kỳ (Không check constraint, Không cascade)
CREATE TABLE tblHanhKiemXepLoai (
    MaTongKet   INT IDENTITY(1,1) NOT NULL,
    MaHocSinh   VARCHAR(15)   NOT NULL,
    MaLop       VARCHAR(10)   NOT NULL,
    HocKy       INT           NOT NULL,
    NamHoc      VARCHAR(20)   NOT NULL,
    HanhKiem    NVARCHAR(20)  NOT NULL CONSTRAINT DF_tblHKXL_HanhKiem DEFAULT (N'Tốt'),
    DiemTB      FLOAT         NULL,
    HocLuc      NVARCHAR(20)  NULL,
    XepLoai     NVARCHAR(50)  NULL,
    CONSTRAINT PK_tblHanhKiemXepLoai PRIMARY KEY (MaTongKet),
    CONSTRAINT FK_tblHKXL_HocSinh FOREIGN KEY (MaHocSinh) REFERENCES tblHocsinh(MaHocSinh),
    CONSTRAINT FK_tblHKXL_Lop FOREIGN KEY (MaLop) REFERENCES tblLophoc(MaLop),
    CONSTRAINT UQ_tblHKXL UNIQUE (MaHocSinh, HocKy, NamHoc)
);
GO

-- =========================================================================
-- 3. CÁC STORED PROCEDURES (CẬP NHẬT/XÓA THỦ CÔNG BẰNG SQL VÀ TRANSACTION)
-- =========================================================================

-- ===================== 3.1. NHÓM MÔN HỌC =====================
CREATE OR ALTER PROCEDURE sp_NhomMon_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaNhomMon, TenNhomMon, GhiChu FROM tblNhommonhoc;
END;
GO

CREATE OR ALTER PROCEDURE sp_NhomMon_Insert
    @MaNhomMon VARCHAR(10),
    @TenNhomMon NVARCHAR(100),
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblNhommonhoc WHERE MaNhomMon = @MaNhomMon)
    BEGIN
        RAISERROR(N'Mã nhóm môn đã tồn tại!', 16, 1);
        RETURN;
    END;
    INSERT INTO tblNhommonhoc (MaNhomMon, TenNhomMon, GhiChu)
    VALUES (@MaNhomMon, @TenNhomMon, @GhiChu);
END;
GO

CREATE OR ALTER PROCEDURE sp_NhomMon_Update
    @MaNhomMon VARCHAR(10),
    @TenNhomMon NVARCHAR(100),
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE tblNhommonhoc
    SET TenNhomMon = @TenNhomMon,
        GhiChu = @GhiChu
    WHERE MaNhomMon = @MaNhomMon;
END;
GO

CREATE OR ALTER PROCEDURE sp_NhomMon_Delete
    @MaNhomMon VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblMonhoc WHERE MaNhomMon = @MaNhomMon)
    BEGIN
        RAISERROR(N'Không thể xóa nhóm môn đã có môn học!', 16, 1);
        RETURN;
    END;
    DELETE FROM tblNhommonhoc WHERE MaNhomMon = @MaNhomMon;
END;
GO

-- ===================== 3.2. MÔN HỌC =====================
CREATE OR ALTER PROCEDURE sp_MonHoc_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        m.MaMonHoc, 
        m.TenMonHoc, 
        m.MaNhomMon, 
        n.TenNhomMon
    FROM tblMonhoc m
    JOIN tblNhommonhoc n ON m.MaNhomMon = n.MaNhomMon
    ORDER BY m.TenMonHoc;
END;
GO

CREATE OR ALTER PROCEDURE sp_MonHoc_GetByKhoiVaNamHoc
    @KhoiLop INT,
    @NamHoc VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        m.MaMonHoc, 
        m.TenMonHoc, 
        m.MaNhomMon, 
        n.TenNhomMon,
        ct.KhoiLop,
        ct.NamHoc
    FROM tblChuongTrinhHoc ct
    JOIN tblMonhoc m ON ct.MaMonHoc = m.MaMonHoc
    JOIN tblNhommonhoc n ON m.MaNhomMon = n.MaNhomMon
    WHERE ct.KhoiLop = @KhoiLop
      AND ct.NamHoc = @NamHoc
    ORDER BY m.TenMonHoc;
END;
GO

CREATE OR ALTER PROCEDURE sp_MonHoc_Insert
    @MaMonHoc VARCHAR(10),
    @TenMonHoc NVARCHAR(100),
    @MaNhomMon VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblMonhoc WHERE MaMonHoc = @MaMonHoc)
    BEGIN
        RAISERROR(N'Mã môn học đã tồn tại!', 16, 1);
        RETURN;
    END;
    INSERT INTO tblMonhoc (MaMonHoc, TenMonHoc, MaNhomMon)
    VALUES (@MaMonHoc, @TenMonHoc, @MaNhomMon);
END;
GO

CREATE OR ALTER PROCEDURE sp_MonHoc_Update
    @MaMonHoc VARCHAR(10),
    @TenMonHoc NVARCHAR(100),
    @MaNhomMon VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE tblMonhoc
    SET TenMonHoc = @TenMonHoc,
        MaNhomMon = @MaNhomMon
    WHERE MaMonHoc = @MaMonHoc;
END;
GO

-- Xóa môn học: Xử lý thủ công các điểm thi liên quan nếu được phép hoặc cảnh báo
CREATE OR ALTER PROCEDURE sp_MonHoc_Delete
    @MaMonHoc VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblDiem WHERE MaMonHoc = @MaMonHoc)
    BEGIN
        RAISERROR(N'Không thể xóa môn học đã có điểm của học sinh!', 16, 1);
        RETURN;
    END;
    IF EXISTS (SELECT 1 FROM tblChuongTrinhHoc WHERE MaMonHoc = @MaMonHoc)
    BEGIN
        RAISERROR(N'Không thể xóa môn học đang được sử dụng trong chương trình học!', 16, 1);
        RETURN;
    END;
    DELETE FROM tblMonhoc WHERE MaMonHoc = @MaMonHoc;
END;
GO

-- ===================== 3.2.1. CHƯƠNG TRÌNH HỌC =====================
CREATE OR ALTER PROCEDURE sp_ChuongTrinhHoc_GetDanhSach
    @KhoiLop INT,
    @NamHoc VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        m.MaMonHoc,
        m.TenMonHoc,
        m.MaNhomMon,
        n.TenNhomMon,
        CAST(CASE WHEN ct.MaMonHoc IS NULL THEN 0 ELSE 1 END AS BIT) AS ApDung
    FROM tblMonhoc m
    JOIN tblNhommonhoc n ON m.MaNhomMon = n.MaNhomMon
    LEFT JOIN tblChuongTrinhHoc ct
           ON ct.MaMonHoc = m.MaMonHoc
          AND ct.KhoiLop = @KhoiLop
          AND ct.NamHoc = @NamHoc
    ORDER BY n.TenNhomMon, m.TenMonHoc 
END;
GO

CREATE OR ALTER PROCEDURE sp_ChuongTrinhHoc_Set
    @MaMonHoc VARCHAR(10),
    @KhoiLop INT,
    @NamHoc VARCHAR(20),
    @ApDung BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF @ApDung = 1
    BEGIN
        IF NOT EXISTS (
            SELECT 1 FROM tblChuongTrinhHoc
            WHERE MaMonHoc = @MaMonHoc AND KhoiLop = @KhoiLop AND NamHoc = @NamHoc
        )
        BEGIN
            INSERT INTO tblChuongTrinhHoc (MaMonHoc, KhoiLop, NamHoc)
            VALUES (@MaMonHoc, @KhoiLop, @NamHoc);
        END;
        RETURN;
    END;

    IF EXISTS (
        SELECT 1
        FROM tblDiem d
        JOIN tblHocsinh h ON d.MaHocSinh = h.MaHocSinh
        JOIN tblLophoc l ON h.MaLop = l.MaLop
        WHERE d.MaMonHoc = @MaMonHoc
          AND l.KhoiLop = @KhoiLop
          AND d.NamHoc = @NamHoc
    )
    BEGIN
        RAISERROR(N'Không thể bỏ môn học đã có điểm trong khối và năm học này!', 16, 1);
        RETURN;
    END;

    DELETE FROM tblChuongTrinhHoc
    WHERE MaMonHoc = @MaMonHoc AND KhoiLop = @KhoiLop AND NamHoc = @NamHoc;
END;
GO

-- ===================== 3.3. LỚP HỌC =====================
CREATE OR ALTER PROCEDURE sp_LopHoc_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        l.MaLop, 
        l.TenLop, 
        l.KhoiLop, 
        l.NamHoc, 
        l.GVCN,
        (SELECT COUNT(1) FROM tblHocsinh h WHERE h.MaLop = l.MaLop) AS SiSo
    FROM tblLophoc l
    ORDER BY l.NamHoc DESC, l.KhoiLop, l.TenLop;
END;
GO

CREATE OR ALTER PROCEDURE sp_LopHoc_GetByKhoiVaNamHoc
    @KhoiLop INT = NULL,
    @NamHoc VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        l.MaLop, 
        l.TenLop, 
        l.KhoiLop, 
        l.NamHoc, 
        l.GVCN,
        (SELECT COUNT(1) FROM tblHocsinh h WHERE h.MaLop = l.MaLop) AS SiSo
    FROM tblLophoc l
    WHERE (@KhoiLop IS NULL OR l.KhoiLop = @KhoiLop)
      AND (@NamHoc IS NULL OR @NamHoc = '' OR l.NamHoc = @NamHoc)
    ORDER BY l.NamHoc DESC, l.KhoiLop, l.TenLop;
END;
GO

CREATE OR ALTER PROCEDURE sp_LopHoc_Insert
    @MaLop VARCHAR(10),
    @TenLop NVARCHAR(50),
    @KhoiLop INT,
    @NamHoc VARCHAR(20),
    @GVCN NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblLophoc WHERE MaLop = @MaLop)
    BEGIN
        RAISERROR(N'Mã lớp học đã tồn tại!', 16, 1);
        RETURN;
    END;
    INSERT INTO tblLophoc (MaLop, TenLop, KhoiLop, NamHoc, GVCN)
    VALUES (@MaLop, @TenLop, @KhoiLop, @NamHoc, @GVCN);
END;
GO

CREATE OR ALTER PROCEDURE sp_LopHoc_Update
    @MaLop VARCHAR(10),
    @TenLop NVARCHAR(50),
    @KhoiLop INT,
    @NamHoc VARCHAR(20),
    @GVCN NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE tblLophoc
    SET TenLop = @TenLop,
        KhoiLop = @KhoiLop,
        NamHoc = @NamHoc,
        GVCN = @GVCN
    WHERE MaLop = @MaLop;
END;
GO

-- Xóa lớp học thủ công: Xóa các bản ghi tổng kết của lớp trước, sau đó xóa lớp (nếu không còn học sinh)
CREATE OR ALTER PROCEDURE sp_LopHoc_Delete
    @MaLop VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblHocsinh WHERE MaLop = @MaLop)
    BEGIN
        RAISERROR(N'Không thể xóa lớp học đang có học sinh! Vui lòng chuyển học sinh sang lớp khác trước.', 16, 1);
        RETURN;
    END;

    BEGIN TRANSACTION;
    BEGIN TRY
        DELETE FROM tblHanhKiemXepLoai WHERE MaLop = @MaLop;
        DELETE FROM tblLophoc WHERE MaLop = @MaLop;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

-- Lên lớp tự động: Cập nhật học sinh thủ công trong Transaction
CREATE OR ALTER PROCEDURE sp_LopHoc_LenLop
    @MaLopCu VARCHAR(10),
    @MaLopMoi VARCHAR(10),
    @TenLopMoi NVARCHAR(50),
    @NamHocMoi VARCHAR(20),
    @GVCNMoi NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        DECLARE @KhoiCu INT;
        SELECT @KhoiCu = KhoiLop FROM tblLophoc WHERE MaLop = @MaLopCu;
        
        IF @KhoiCu IS NULL
        BEGIN
            RAISERROR(N'Lớp cũ không tồn tại!', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        IF @KhoiCu >= 9
        BEGIN
            RAISERROR(N'Học sinh khối 9 đã tốt nghiệp THCS, không thể lên lớp tiếp!', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END;

        DECLARE @KhoiMoi INT = @KhoiCu + 1;

        IF NOT EXISTS (SELECT 1 FROM tblLophoc WHERE MaLop = @MaLopMoi)
        BEGIN
            INSERT INTO tblLophoc (MaLop, TenLop, KhoiLop, NamHoc, GVCN)
            VALUES (@MaLopMoi, @TenLopMoi, @KhoiMoi, @NamHocMoi, @GVCNMoi);
        END;

        -- Cập nhật thủ công chuyển học sinh sang lớp mới
        UPDATE tblHocsinh
        SET MaLop = @MaLopMoi
        WHERE MaLop = @MaLopCu;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

-- ===================== 3.4. HỌC SINH =====================
CREATE OR ALTER PROCEDURE sp_HocSinh_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        h.MaHocSinh,
        h.HoTen,
        h.NgaySinh,
        h.GioiTinh,
        CASE WHEN h.GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinhText,
        h.DiaChi,
        h.DienThoai,
        h.MaLop,
        l.TenLop,
        l.KhoiLop,
        l.NamHoc
    FROM tblHocsinh h
    JOIN tblLophoc l ON h.MaLop = l.MaLop
    ORDER BY l.TenLop, h.HoTen
END;
GO

-- sp_HocSinh_GetByLop
CREATE OR ALTER PROCEDURE sp_HocSinh_GetByLop
    @MaLop VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        h.MaHocSinh,
        h.HoTen,
        h.NgaySinh,
        h.GioiTinh,
        CASE WHEN h.GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinhText,
        h.DiaChi,
        h.DienThoai,
        h.MaLop,
        l.TenLop,
        l.KhoiLop,
        l.NamHoc
    FROM tblHocsinh h
    JOIN tblLophoc l ON h.MaLop = l.MaLop
    WHERE h.MaLop = @MaLop
    ORDER BY h.HoTen
END;
GO

-- sp_HocSinh_Insert
CREATE OR ALTER PROCEDURE sp_HocSinh_Insert
    @MaHocSinh VARCHAR(15),
    @HoTen NVARCHAR(100),
    @NgaySinh DATETIME,
    @GioiTinh BIT,
    @DiaChi NVARCHAR(255) = NULL,
    @DienThoai VARCHAR(15) = NULL,
    @MaLop VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblHocsinh WHERE MaHocSinh = @MaHocSinh)
    BEGIN
        RAISERROR(N'Mã học sinh đã tồn tại!', 16, 1);
        RETURN;
    END;
    INSERT INTO tblHocsinh (MaHocSinh, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, MaLop)
    VALUES (@MaHocSinh, @HoTen, @NgaySinh, @GioiTinh, @DiaChi, @DienThoai, @MaLop)
END;
GO

-- sp_HocSinh_Update
CREATE OR ALTER PROCEDURE sp_HocSinh_Update
    @MaHocSinh VARCHAR(15),
    @HoTen NVARCHAR(100),
    @NgaySinh DATETIME,
    @GioiTinh BIT,
    @DiaChi NVARCHAR(255) = NULL,
    @DienThoai VARCHAR(15) = NULL,
    @MaLop VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE tblHocsinh
    SET HoTen = @HoTen,
        NgaySinh = @NgaySinh,
        GioiTinh = @GioiTinh,
        DiaChi = @DiaChi,
        DienThoai = @DienThoai,
        MaLop = @MaLop
    WHERE MaHocSinh = @MaHocSinh 
END;
GO

-- Xóa học sinh: THỰC HIỆN XÓA THỦ CÔNG BẰNG SQL TRANSACTION (Không dùng CASCADE)
CREATE OR ALTER PROCEDURE sp_HocSinh_Delete
    @MaHocSinh VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        -- 1. Xóa các điểm kiểm tra của học sinh trước
        DELETE FROM tblDiem WHERE MaHocSinh = @MaHocSinh;

        -- 2. Xóa các bản ghi tổng kết xếp loại của học sinh
        DELETE FROM tblHanhKiemXepLoai WHERE MaHocSinh = @MaHocSinh;

        -- 3. Xóa thông tin học sinh
        DELETE FROM tblHocsinh WHERE MaHocSinh = @MaHocSinh;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE sp_HocSinh_ChuyenLop
    @MaHocSinh VARCHAR(15),
    @MaLopMoi VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM tblLophoc WHERE MaLop = @MaLopMoi)
    BEGIN
        RAISERROR(N'Lớp mới không tồn tại!', 16, 1);
        RETURN;
    END;
    UPDATE tblHocsinh
    SET MaLop = @MaLopMoi
    WHERE MaHocSinh = @MaHocSinh;
END;
GO

-- ===================== 3.5. LOẠI ĐIỂM =====================
CREATE OR ALTER PROCEDURE sp_LoaiDiem_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaLoaiDiem, TenLoaiDiem, HeSo FROM tblLoaidiem;
END;
GO

CREATE OR ALTER PROCEDURE sp_LoaiDiem_Insert
    @MaLoaiDiem VARCHAR(10),
    @TenLoaiDiem NVARCHAR(50),
    @HeSo FLOAT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblLoaidiem WHERE MaLoaiDiem = @MaLoaiDiem)
    BEGIN
        RAISERROR(N'Mã loại điểm đã tồn tại!', 16, 1);
        RETURN;
    END;
    INSERT INTO tblLoaidiem (MaLoaiDiem, TenLoaiDiem, HeSo)
    VALUES (@MaLoaiDiem, @TenLoaiDiem, @HeSo);
END;
GO

CREATE OR ALTER PROCEDURE sp_LoaiDiem_Update
    @MaLoaiDiem VARCHAR(10),
    @TenLoaiDiem NVARCHAR(50),
    @HeSo FLOAT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE tblLoaidiem
    SET TenLoaiDiem = @TenLoaiDiem,
        HeSo = @HeSo
    WHERE MaLoaiDiem = @MaLoaiDiem;
END;
GO

CREATE OR ALTER PROCEDURE sp_LoaiDiem_Delete
    @MaLoaiDiem VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblDiem WHERE MaLoaiDiem = @MaLoaiDiem)
    BEGIN
        RAISERROR(N'Không thể xóa loại điểm đã có dữ liệu điểm!', 16, 1);
        RETURN;
    END;
    DELETE FROM tblLoaidiem WHERE MaLoaiDiem = @MaLoaiDiem;
END;
GO

-- ===================== 3.6. ĐIỂM THI & KIỂM TRA =====================
CREATE OR ALTER PROCEDURE sp_Diem_GetByHocSinhMonHocKy
    @MaHocSinh VARCHAR(15),
    @MaMonHoc VARCHAR(10),
    @HocKy INT,
    @NamHoc VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        d.MaDiem,
        d.MaHocSinh,
        d.MaMonHoc,
        d.MaLoaiDiem,
        ld.TenLoaiDiem,
        ld.HeSo,
        d.HocKy,
        d.NamHoc,
        d.DiemSo,
        d.NgayKiemTra
    FROM tblDiem d
    JOIN tblLoaidiem ld ON d.MaLoaiDiem = ld.MaLoaiDiem
    WHERE d.MaHocSinh = @MaHocSinh
      AND d.MaMonHoc = @MaMonHoc
      AND d.HocKy = @HocKy
      AND d.NamHoc = @NamHoc
    ORDER BY ld.HeSo, d.NgayKiemTra;
END;
GO

CREATE OR ALTER PROCEDURE sp_Diem_GetBangDiemMonHocLop
    @MaLop VARCHAR(10),
    @MaMonHoc VARCHAR(10),
    @HocKy INT,
    @NamHoc VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        d.MaDiem,
        h.MaHocSinh,
        h.HoTen,
        d.MaMonHoc,
        m.TenMonHoc,
        d.MaLoaiDiem,
        ld.TenLoaiDiem,
        ld.HeSo,
        d.HocKy,
        d.NamHoc,
        d.DiemSo,
        d.NgayKiemTra
    FROM tblHocsinh h
    LEFT JOIN tblDiem d ON h.MaHocSinh = d.MaHocSinh 
                   AND d.MaMonHoc = @MaMonHoc 
                   AND d.HocKy = @HocKy 
                   AND d.NamHoc = @NamHoc
    LEFT JOIN tblMonhoc m ON d.MaMonHoc = m.MaMonHoc
    LEFT JOIN tblLoaidiem ld ON d.MaLoaiDiem = ld.MaLoaiDiem
    WHERE h.MaLop = @MaLop
    ORDER BY h.HoTen, ld.HeSo;
END;
GO

CREATE OR ALTER PROCEDURE sp_Diem_Insert
    @MaHocSinh VARCHAR(15),
    @MaMonHoc VARCHAR(10),
    @MaLoaiDiem VARCHAR(10),
    @HocKy INT,
    @NamHoc VARCHAR(20),
    @DiemSo FLOAT,
    @NgayKiemTra DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @NgayKiemTra IS NULL SET @NgayKiemTra = GETDATE();

    IF NOT EXISTS (
        SELECT 1
        FROM tblHocsinh h
        JOIN tblLophoc l ON h.MaLop = l.MaLop
        JOIN tblChuongTrinhHoc ct
          ON ct.KhoiLop = l.KhoiLop
         AND ct.NamHoc = l.NamHoc
         AND ct.MaMonHoc = @MaMonHoc
        WHERE h.MaHocSinh = @MaHocSinh
          AND l.NamHoc = @NamHoc
    )
    BEGIN
        RAISERROR(N'Môn học không thuộc chương trình của học sinh trong năm học này!', 16, 1);
        RETURN;
    END;

    INSERT INTO tblDiem (MaHocSinh, MaMonHoc, MaLoaiDiem, HocKy, NamHoc, DiemSo, NgayKiemTra)
    VALUES (@MaHocSinh, @MaMonHoc, @MaLoaiDiem, @HocKy, @NamHoc, @DiemSo, @NgayKiemTra);
    
    SELECT SCOPE_IDENTITY() AS MaDiem;
END;
GO

CREATE OR ALTER PROCEDURE sp_Diem_Update
    @MaDiem INT,
    @MaLoaiDiem VARCHAR(10),
    @DiemSo FLOAT,
    @NgayKiemTra DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE tblDiem
    SET MaLoaiDiem = @MaLoaiDiem,
        DiemSo = @DiemSo,
        NgayKiemTra = ISNULL(@NgayKiemTra, NgayKiemTra)
    WHERE MaDiem = @MaDiem;
END;
GO

CREATE OR ALTER PROCEDURE sp_Diem_TraCuu
    @MaLop VARCHAR(10),
    @MaHocSinh VARCHAR(15) = NULL,
    @MaMonHoc VARCHAR(10) = NULL,
    @HocKy INT,
    @NamHoc VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        h.MaHocSinh,
        h.HoTen,
        l.TenLop,
        m.TenMonHoc,
        ld.TenLoaiDiem,
        ld.HeSo,
        d.HocKy,
        d.NamHoc,
        d.DiemSo,
        d.NgayKiemTra
    FROM tblDiem d
    JOIN tblHocsinh h ON d.MaHocSinh = h.MaHocSinh
    JOIN tblLophoc l ON h.MaLop = l.MaLop
    JOIN tblMonhoc m ON d.MaMonHoc = m.MaMonHoc
    JOIN tblLoaidiem ld ON d.MaLoaiDiem = ld.MaLoaiDiem
    WHERE h.MaLop = @MaLop
      AND d.HocKy = @HocKy
      AND d.NamHoc = @NamHoc
      AND (@MaHocSinh IS NULL OR @MaHocSinh = '' OR d.MaHocSinh = @MaHocSinh)
      AND (@MaMonHoc IS NULL OR @MaMonHoc = '' OR d.MaMonHoc = @MaMonHoc)
    ORDER BY h.HoTen, m.TenMonHoc, ld.HeSo, d.NgayKiemTra;
END;
GO

CREATE OR ALTER PROCEDURE sp_Diem_Delete
    @MaDiem INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM tblDiem WHERE MaDiem = @MaDiem;
END;
GO

-- ===================== 3.7. TỔNG KẾT & XẾP LOẠI =====================
CREATE OR ALTER PROCEDURE sp_TongKet_TinhDiemTBMonHocSinh
    @MaHocSinh VARCHAR(15),
    @MaMonHoc VARCHAR(10),
    @HocKy INT,
    @NamHoc VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        @MaHocSinh AS MaHocSinh,
        @MaMonHoc AS MaMonHoc,
        ROUND(SUM(d.DiemSo * ld.HeSo) / SUM(ld.HeSo), 1) AS DiemTBMon,
        COUNT(d.MaDiem) AS SoDauDiem
    FROM tblDiem d
    JOIN tblLoaidiem ld ON d.MaLoaiDiem = ld.MaLoaiDiem
    WHERE d.MaHocSinh = @MaHocSinh
      AND d.MaMonHoc = @MaMonHoc
      AND d.HocKy = @HocKy
      AND d.NamHoc = @NamHoc;
END;
GO

CREATE OR ALTER PROCEDURE sp_TongKet_GetDanhSachTongKetLop
    @MaLop VARCHAR(10),
    @HocKy INT,
    @NamHoc VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        h.MaHocSinh,
        h.HoTen,
        h.NgaySinh,
        CASE WHEN h.GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinhText,
        ISNULL(xl.HanhKiem, N'Tốt') AS HanhKiem,
        xl.DiemTB,
        xl.HocLuc,
        xl.XepLoai
    FROM tblHocsinh h
    LEFT JOIN tblHanhKiemXepLoai xl 
           ON h.MaHocSinh = xl.MaHocSinh 
          AND xl.HocKy = @HocKy 
          AND xl.NamHoc = @NamHoc
    WHERE h.MaLop = @MaLop
    ORDER BY h.HoTen 
END;
GO

CREATE OR ALTER PROCEDURE sp_TongKet_TinhTongKetLop
    @MaLop VARCHAR(10),
    @HocKy INT,
    @NamHoc VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH DiemTBMon AS (
        SELECT
            d.MaHocSinh,
            d.MaMonHoc,
            ROUND(SUM(d.DiemSo * ld.HeSo) / NULLIF(SUM(ld.HeSo), 0), 1) AS DiemTBMon
        FROM tblDiem d
        JOIN tblLoaidiem ld ON d.MaLoaiDiem = ld.MaLoaiDiem
        WHERE d.HocKy = @HocKy AND d.NamHoc = @NamHoc
        GROUP BY d.MaHocSinh, d.MaMonHoc
    )
    SELECT
        h.MaHocSinh,
        h.HoTen,
        h.NgaySinh,
        CASE WHEN h.GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinhText,
        ISNULL(xl.HanhKiem, N'Tốt') AS HanhKiem,
        ROUND(AVG(CAST(tb.DiemTBMon AS FLOAT)), 1) AS DiemTB,
        MIN(CAST(tb.DiemTBMon AS FLOAT)) AS DiemThapNhat,
        COUNT(tb.MaMonHoc) AS SoMonCoDiem,
        COUNT(ct.MaMonHoc) AS SoMonTrongChuongTrinh,
        xl.HocLuc,
        xl.XepLoai
    FROM tblHocsinh h
    JOIN tblLophoc l ON h.MaLop = l.MaLop
    LEFT JOIN tblChuongTrinhHoc ct
           ON ct.KhoiLop = l.KhoiLop
          AND ct.NamHoc = @NamHoc
    LEFT JOIN DiemTBMon tb
           ON tb.MaHocSinh = h.MaHocSinh
          AND tb.MaMonHoc = ct.MaMonHoc
    LEFT JOIN tblHanhKiemXepLoai xl
           ON xl.MaHocSinh = h.MaHocSinh
          AND xl.HocKy = @HocKy
          AND xl.NamHoc = @NamHoc
    WHERE h.MaLop = @MaLop
    GROUP BY h.MaHocSinh, h.HoTen, h.NgaySinh, h.GioiTinh,
             xl.HanhKiem, xl.HocLuc, xl.XepLoai
    ORDER BY h.HoTen 
END;
GO

CREATE OR ALTER PROCEDURE sp_TongKet_LuuXepLoai
    @MaHocSinh VARCHAR(15),
    @MaLop VARCHAR(10),
    @HocKy INT,
    @NamHoc VARCHAR(20),
    @HanhKiem NVARCHAR(20),
    @DiemTB FLOAT,
    @HocLuc NVARCHAR(20),
    @XepLoai NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblHanhKiemXepLoai WHERE MaHocSinh = @MaHocSinh AND HocKy = @HocKy AND NamHoc = @NamHoc)
    BEGIN
        UPDATE tblHanhKiemXepLoai
        SET MaLop = @MaLop,
            HanhKiem = @HanhKiem,
            DiemTB = @DiemTB,
            HocLuc = @HocLuc,
            XepLoai = @XepLoai
        WHERE MaHocSinh = @MaHocSinh AND HocKy = @HocKy AND NamHoc = @NamHoc;
    END
    ELSE
    BEGIN
        INSERT INTO tblHanhKiemXepLoai (MaHocSinh, MaLop, HocKy, NamHoc, HanhKiem, DiemTB, HocLuc, XepLoai)
        VALUES (@MaHocSinh, @MaLop, @HocKy, @NamHoc, @HanhKiem, @DiemTB, @HocLuc, @XepLoai);
    END;
END;
GO

-- ===================== 3.8. BÁO CÁO =====================
CREATE OR ALTER PROCEDURE sp_BaoCao_BangDiemMonHoc
    @MaLop VARCHAR(10),
    @MaMonHoc VARCHAR(10),
    @HocKy INT,
    @NamHoc VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH DiemTBMon AS (
        SELECT d.MaHocSinh,
               ROUND(SUM(d.DiemSo * ld.HeSo) / NULLIF(SUM(ld.HeSo), 0), 1) AS DiemTBMon
        FROM tblDiem d
        JOIN tblLoaidiem ld ON d.MaLoaiDiem = ld.MaLoaiDiem
        WHERE d.MaMonHoc = @MaMonHoc AND d.HocKy = @HocKy AND d.NamHoc = @NamHoc
        GROUP BY d.MaHocSinh
    )
    SELECT
        l.MaLop, l.TenLop, l.KhoiLop, l.NamHoc,
        m.MaMonHoc, m.TenMonHoc,
        h.MaHocSinh, h.HoTen,
        d.MaDiem, d.MaLoaiDiem, ld.TenLoaiDiem, ld.HeSo,
        d.DiemSo, d.NgayKiemTra, tb.DiemTBMon,
        @HocKy AS HocKy
    FROM tblHocsinh h
    JOIN tblLophoc l ON h.MaLop = l.MaLop
    CROSS JOIN tblMonhoc m
    LEFT JOIN tblDiem d
           ON d.MaHocSinh = h.MaHocSinh
          AND d.MaMonHoc = @MaMonHoc
          AND d.HocKy = @HocKy
          AND d.NamHoc = @NamHoc
    LEFT JOIN tblLoaidiem ld ON d.MaLoaiDiem = ld.MaLoaiDiem
    LEFT JOIN DiemTBMon tb ON tb.MaHocSinh = h.MaHocSinh
    WHERE h.MaLop = @MaLop AND m.MaMonHoc = @MaMonHoc
    ORDER BY h.HoTen, ld.HeSo, d.NgayKiemTra;
END;
GO

CREATE OR ALTER PROCEDURE sp_BaoCao_TongKetLop
    @MaLop VARCHAR(10),
    @HocKy INT,
    @NamHoc VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        l.MaLop, l.TenLop, l.KhoiLop, l.NamHoc,
        h.MaHocSinh, h.HoTen, h.NgaySinh,
        CASE WHEN h.GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinhText,
        xl.HanhKiem, xl.DiemTB, xl.HocLuc, xl.XepLoai,
        @HocKy AS HocKy
    FROM tblHocsinh h
    JOIN tblLophoc l ON h.MaLop = l.MaLop
    LEFT JOIN tblHanhKiemXepLoai xl
           ON xl.MaHocSinh = h.MaHocSinh
          AND xl.HocKy = @HocKy
          AND xl.NamHoc = @NamHoc
    WHERE h.MaLop = @MaLop
    ORDER BY h.HoTen 
END;
GO

CREATE OR ALTER PROCEDURE sp_BaoCao_PhieuKetQuaHocSinh
    @MaHocSinh VARCHAR(15),
    @HocKy INT,
    @NamHoc VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH DiemTBMon AS (
        SELECT d.MaHocSinh, d.MaMonHoc,
               ROUND(SUM(d.DiemSo * ld.HeSo) / NULLIF(SUM(ld.HeSo), 0), 1) AS DiemTBMon,
               COUNT(d.MaDiem) AS SoDauDiem
        FROM tblDiem d
        JOIN tblLoaidiem ld ON d.MaLoaiDiem = ld.MaLoaiDiem
        WHERE d.MaHocSinh = @MaHocSinh AND d.HocKy = @HocKy AND d.NamHoc = @NamHoc
        GROUP BY d.MaHocSinh, d.MaMonHoc
    )
    SELECT
        h.MaHocSinh, h.HoTen, h.NgaySinh,
        CASE WHEN h.GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS GioiTinhText,
        l.MaLop, l.TenLop, l.KhoiLop, l.NamHoc,
        m.MaMonHoc, m.TenMonHoc,
        tb.DiemTBMon, ISNULL(tb.SoDauDiem, 0) AS SoDauDiem,
        xl.HanhKiem, xl.DiemTB, xl.HocLuc, xl.XepLoai,
        @HocKy AS HocKy
    FROM tblHocsinh h
    JOIN tblLophoc l ON h.MaLop = l.MaLop
    JOIN tblChuongTrinhHoc ct ON ct.KhoiLop = l.KhoiLop AND ct.NamHoc = @NamHoc
    JOIN tblMonhoc m ON ct.MaMonHoc = m.MaMonHoc
    LEFT JOIN DiemTBMon tb ON tb.MaHocSinh = h.MaHocSinh AND tb.MaMonHoc = m.MaMonHoc
    LEFT JOIN tblHanhKiemXepLoai xl
           ON xl.MaHocSinh = h.MaHocSinh
          AND xl.HocKy = @HocKy
          AND xl.NamHoc = @NamHoc
    WHERE h.MaHocSinh = @MaHocSinh
    ORDER BY m.TenMonHoc 
END;
GO

-- =========================================================================
-- 4. DỮ LIỆU MẪU BAN ĐẦU
-- =========================================================================

-- 4.1. Nhóm môn học
INSERT INTO tblNhommonhoc (MaNhomMon, TenNhomMon, GhiChu) VALUES
('NM01', N'Nhóm Toán - Tin', N'Toán học, Tin học'),
('NM02', N'Nhóm Khoa học Tự nhiên', N'Vật lý, Hóa học, Sinh học, KHTN'),
('NM03', N'Nhóm Ngữ văn - Xã hội', N'Ngữ văn, Lịch sử, Địa lý, GDCD'),
('NM04', N'Nhóm Ngoại ngữ', N'Tiếng Anh'),
('NM05', N'Nhóm Năng khiếu - Thể chất', N'Thể dục, Âm nhạc, Mỹ thuật, Công nghệ');
GO

-- 4.2. Danh mục loại điểm chuẩn theo đề bài
INSERT INTO tblLoaidiem (MaLoaiDiem, TenLoaiDiem, HeSo) VALUES
('LD01', N'Kiểm tra miệng', 1.0),
('LD02', N'Kiểm tra 15 phút', 1.0),
('LD03', N'Kiểm tra 1 tiết', 2.0),
('LD04', N'Thi học kỳ', 3.0);
GO

-- 4.3. Danh mục môn học dùng chung
INSERT INTO tblMonhoc (MaMonHoc, TenMonHoc, MaNhomMon) VALUES
('TOAN', N'Toán', 'NM01'),
('VAN',  N'Ngữ văn', 'NM03'),
('ANH',  N'Tiếng Anh', 'NM04'),
('KHTN', N'Khoa học tự nhiên', 'NM02'),
('LSD',  N'Lịch sử & Địa lý', 'NM03'),
('TIN',  N'Tin học', 'NM01'),
('GDCD', N'Giáo dục công dân', 'NM03'),
('LY',   N'Vật lý', 'NM02'),
('HOA',  N'Hóa học', 'NM02');
GO

-- 4.4. Chương trình học năm 2023-2024 theo từng khối
INSERT INTO tblChuongTrinhHoc (MaMonHoc, KhoiLop, NamHoc) VALUES
('TOAN', 6, '2023-2024'), ('VAN', 6, '2023-2024'), ('ANH', 6, '2023-2024'),
('KHTN', 6, '2023-2024'), ('LSD', 6, '2023-2024'), ('TIN', 6, '2023-2024'), ('GDCD', 6, '2023-2024'),
('TOAN', 7, '2023-2024'), ('VAN', 7, '2023-2024'), ('ANH', 7, '2023-2024'),
('KHTN', 7, '2023-2024'), ('LSD', 7, '2023-2024'),
('TOAN', 8, '2023-2024'), ('VAN', 8, '2023-2024'), ('ANH', 8, '2023-2024'),
('LY', 8, '2023-2024'), ('HOA', 8, '2023-2024'),
('TOAN', 9, '2023-2024'), ('VAN', 9, '2023-2024'), ('ANH', 9, '2023-2024'),
('LY', 9, '2023-2024'), ('HOA', 9, '2023-2024');
GO

-- 4.5. Danh mục lớp học
INSERT INTO tblLophoc (MaLop, TenLop, KhoiLop, NamHoc, GVCN) VALUES
('L6A',  N'Lớp 6A', 6, '2023-2024', N'Nguyễn Thị Mai'),
('L6B',  N'Lớp 6B', 6, '2023-2024', N'Trần Văn Hùng'),
('L7A',  N'Lớp 7A', 7, '2023-2024', N'Lê Thu Hà'),
('L8A',  N'Lớp 8A', 8, '2023-2024', N'Phạm Quốc Tuấn'),
('L9A',  N'Lớp 9A', 9, '2023-2024', N'Vũ Hoàng Nam');
GO

-- 4.6. Danh mục học sinh
INSERT INTO tblHocsinh (MaHocSinh, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, MaLop) VALUES
('HS001', N'Nguyễn Minh An',   '2012-03-15', 1, N'12 Hai Bà Trưng, Hà Nội', '0912345678', 'L6A'),
('HS002', N'Trần Thị Bích',    '2012-07-22', 0, N'45 Đội Cấn, Hà Nội',       '0987654321', 'L6A'),
('HS003', N'Lê Hoàng Cường',   '2012-11-05', 1, N'78 Cầu Giấy, Hà Nội',     '0901234567', 'L6A'),
('HS004', N'Phạm Thu Dung',    '2012-01-30', 0, N'89 Giải Phóng, Hà Nội',    '0934567890', 'L6A'),
('HS005', N'Vũ Đức Dũng',      '2012-09-18', 1, N'56 Hoàng Hoa Thám, Hà Nội','0945678901', 'L6A'),
('HS006', N'Đỗ Quỳnh Nga',     '2011-04-12', 0, N'23 Nguyễn Trãi, Hà Nội',   '0956789012', 'L7A'),
('HS007', N'Hoàng Anh Tuấn',   '2011-08-25', 1, N'67 Tây Sơn, Hà Nội',       '0967890123', 'L7A'),
('HS008', N'Bùi Thanh Trúc',   '2010-05-19', 0, N'34 Chùa Bộc, Hà Nội',      '0978901234', 'L8A');
GO

-- 4.7. Điểm mẫu cho học sinh L6A môn Toán học kỳ 1 năm 2023-2024
INSERT INTO tblDiem (MaHocSinh, MaMonHoc, MaLoaiDiem, HocKy, NamHoc, DiemSo, NgayKiemTra) VALUES
-- HS001
('HS001', 'TOAN', 'LD01', 1, '2023-2024', 9.0, '2023-09-20'),
('HS001', 'TOAN', 'LD02', 1, '2023-2024', 8.5, '2023-10-15'),
('HS001', 'TOAN', 'LD03', 1, '2023-2024', 9.0, '2023-11-10'),
('HS001', 'TOAN', 'LD04', 1, '2023-2024', 8.5, '2023-12-22'),
-- HS002
('HS002', 'TOAN', 'LD01', 1, '2023-2024', 7.5, '2023-09-20'),
('HS002', 'TOAN', 'LD02', 1, '2023-2024', 8.0, '2023-10-15'),
('HS002', 'TOAN', 'LD03', 1, '2023-2024', 7.0, '2023-11-10'),
('HS002', 'TOAN', 'LD04', 1, '2023-2024', 7.5, '2023-12-22'),
-- HS003
('HS003', 'TOAN', 'LD01', 1, '2023-2024', 6.0, '2023-09-20'),
('HS003', 'TOAN', 'LD02', 1, '2023-2024', 6.5, '2023-10-15'),
('HS003', 'TOAN', 'LD03', 1, '2023-2024', 5.5, '2023-11-10'),
('HS003', 'TOAN', 'LD04', 1, '2023-2024', 6.0, '2023-12-22');
GO

PRINT N'Khởi tạo Cơ sở dữ liệu QL_DiemTHCS mới thành công!';
GO
