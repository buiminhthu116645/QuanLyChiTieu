USE master;
GO
-- Xóa CSDL cũ nếu có (chỉ dùng khi phát triển; sẽ mất hết dữ liệu!)
IF DB_ID('QuanLyChiTieu') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyChiTieu SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyChiTieu;
END
GO
CREATE DATABASE QuanLyChiTieu;
GO
USE QuanLyChiTieu;
GO

CREATE TABLE NguoiDung (
    MaND        INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50)  NOT NULL UNIQUE,
    MatKhauHash VARCHAR(64)   NOT NULL,
    HoTen       NVARCHAR(100) NOT NULL,
    Email       NVARCHAR(100) NULL,
    NgayTao     DATETIME      NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Vi (
    MaVi       INT IDENTITY(1,1) PRIMARY KEY,
    MaND       INT NOT NULL FOREIGN KEY REFERENCES NguoiDung(MaND),
    TenVi      NVARCHAR(50) NOT NULL,
    SoDuBanDau DECIMAL(18,0) NOT NULL DEFAULT 0
);

CREATE TABLE DanhMuc (
    MaDM  INT IDENTITY(1,1) PRIMARY KEY,
    MaND  INT NOT NULL FOREIGN KEY REFERENCES NguoiDung(MaND),
    TenDM NVARCHAR(50) NOT NULL,
    Loai  NVARCHAR(10) NOT NULL CHECK (Loai IN (N'Thu', N'Chi'))
);

CREATE TABLE GiaoDich (
    MaGD   INT IDENTITY(1,1) PRIMARY KEY,
    MaND   INT NOT NULL FOREIGN KEY REFERENCES NguoiDung(MaND),
    MaVi   INT NOT NULL FOREIGN KEY REFERENCES Vi(MaVi),
    MaDM   INT NOT NULL FOREIGN KEY REFERENCES DanhMuc(MaDM),
    SoTien DECIMAL(18,0) NOT NULL CHECK (SoTien > 0),
    NgayGD DATE NOT NULL,
    GhiChu NVARCHAR(200) NULL
);

CREATE TABLE NganSach (
    MaNS        INT IDENTITY(1,1) PRIMARY KEY,
    MaND        INT NOT NULL FOREIGN KEY REFERENCES NguoiDung(MaND),
    MaDM        INT NOT NULL FOREIGN KEY REFERENCES DanhMuc(MaDM),
    SoTienToiDa DECIMAL(18,0) NOT NULL CHECK (SoTienToiDa > 0),
    Thang       INT NOT NULL CHECK (Thang BETWEEN 1 AND 12),
    Nam         INT NOT NULL,
    CONSTRAINT UQ_NganSach UNIQUE (MaND, MaDM, Thang, Nam)
);
GO

-- ===== DỮ LIỆU MẪU (tài khoản admin, mật khẩu 123456) =====
INSERT INTO NguoiDung (TenDangNhap, MatKhauHash, HoTen, Email) VALUES
(N'admin', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Nguyễn Văn A', 'a@gmail.com');

INSERT INTO DanhMuc (MaND, TenDM, Loai) VALUES
(1, N'Ăn uống', N'Chi'), (1, N'Đi lại', N'Chi'), (1, N'Mua sắm', N'Chi'),
(1, N'Giải trí', N'Chi'), (1, N'Lương', N'Thu'),  (1, N'Thưởng', N'Thu');

INSERT INTO Vi (MaND, TenVi, SoDuBanDau) VALUES
(1, N'Tiền mặt', 2000000),
(1, N'Ngân hàng', 10000000);

DECLARE @today DATE = CAST(GETDATE() AS DATE);
INSERT INTO GiaoDich (MaND, MaVi, MaDM, SoTien, NgayGD, GhiChu) VALUES
(1, 2, 5, 8000000, @today,                 N'Lương tháng'),
(1, 1, 1, 50000,   @today,                 N'Ăn sáng'),
(1, 1, 1, 120000,  DATEADD(DAY,-1,@today), N'Ăn trưa với bạn'),
(1, 1, 2, 30000,   DATEADD(DAY,-1,@today), N'Đổ xăng'),
(1, 2, 3, 500000,  DATEADD(DAY,-2,@today), N'Mua áo');

INSERT INTO NganSach (MaND, MaDM, SoTienToiDa, Thang, Nam)
VALUES (1, 1, 1000000, MONTH(GETDATE()), YEAR(GETDATE()));
GO
