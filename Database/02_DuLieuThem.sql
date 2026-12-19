USE QuanLyChiTieu;
GO
DECLARE @t DATE = CAST(GETDATE() AS DATE);
INSERT INTO GiaoDich (MaND, MaVi, MaDM, SoTien, NgayGD, GhiChu) VALUES
(1, 1, 1, 65000,   DATEADD(DAY,-3,@t),   N'Ăn sáng'),
(1, 1, 1, 90000,   DATEADD(DAY,-5,@t),   N'Ăn tối'),
(1, 1, 2, 50000,   DATEADD(DAY,-6,@t),   N'Gửi xe và xăng'),
(1, 2, 4, 200000,  DATEADD(DAY,-7,@t),   N'Xem phim'),
(1, 2, 5, 8000000, DATEADD(MONTH,-1,@t), N'Lương tháng trước'),
(1, 1, 1, 150000,  DATEADD(MONTH,-1,@t), N'Ăn uống tháng trước'),
(1, 1, 2, 100000,  DATEADD(MONTH,-1,@t), N'Đi lại tháng trước'),
(1, 2, 3, 700000,  DATEADD(MONTH,-1,@t), N'Mua sắm tháng trước'),
(1, 2, 5, 8000000, DATEADD(MONTH,-2,@t), N'Lương 2 tháng trước'),
(1, 1, 1, 180000,  DATEADD(MONTH,-2,@t), N'Ăn uống'),
(1, 2, 6, 1000000, DATEADD(MONTH,-2,@t), N'Thưởng'),
(1, 1, 4, 250000,  DATEADD(MONTH,-2,@t), N'Giải trí');
GO
