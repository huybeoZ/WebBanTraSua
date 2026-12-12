CREATE DATABASE [2500014801];
GO
USE [2500014801];
GO

-- 1. Bảng Tài khoản (Phục vụ chức năng Login)
CREATE TABLE TaiKhoan (
    Username VARCHAR(50) PRIMARY KEY,
    Password VARCHAR(50) NOT NULL,
    HoTen NVARCHAR(100)
);

-- 2. Bảng Sản phẩm trà sữa
CREATE TABLE SanPham (
    MaSP INT IDENTITY(1,1) PRIMARY KEY,
    TenSP NVARCHAR(100) NOT NULL,
    GiaTien DECIMAL(18,0) NOT NULL,
    MoTa NVARCHAR(MAX),
    HinhAnh VARCHAR(255) -- Có thể lưu tên file ảnh hoặc để trống
);

-- 3. Bảng Hóa đơn (Lưu thông tin sau khi bấm Thanh toán)
CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) FOREIGN KEY REFERENCES TaiKhoan(Username),
    NgayLap DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,0) NOT NULL
);

-- 4. Bảng Chi tiết hóa đơn (Danh sách món đã thanh toán trong hóa đơn đó)
CREATE TABLE ChiTietHoaDon (
    MaHD INT FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaSP INT FOREIGN KEY REFERENCES SanPham(MaSP),
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18,0) NOT NULL,
    PRIMARY KEY (MaHD, MaSP)
);

-- Thêm dữ liệu mẫu để test
INSERT INTO TaiKhoan VALUES ('admin', '123', N'Quản trị viên'), ('svtest', '123', N'Khách hàng Test');

INSERT INTO SanPham (TenSP, GiaTien, MoTa) VALUES 
(N'Trà Sữa Trân Châu Đường Đen', 35000, N'Sữa tươi thanh trùng kết hợp trân châu nấu đường đen dẻo thơm.'),
(N'Trà Đào Cam Sả', 30000, N'Trà đen ủ lạnh thanh mát cùng đào miếng giòn và hương sả tự nhiên.'),
(N'Trà Sữa Matcha Đậu Đỏ', 40000, N'Bột Matcha Nhật Bản đậm vị phủ lớp đậu đỏ hầm mềm ngọt dịu.'),
(N'Hồng Trà Kem Cheese', 38000, N'Hồng trà nguyên lá kết hợp lớp kem phô mai mặn béo ngậy.');