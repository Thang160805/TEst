using Microsoft.EntityFrameworkCore;

namespace DACN.Models
{
    public static class DatabaseSchemaInitializer
    {
        public static async Task EnsureCartToppingTablesAsync(DataContext db)
        {
            if (!await db.Database.CanConnectAsync())
            {
                return;
            }

            await db.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID(N'[dbo].[ChiTietGioHang]', N'U') IS NOT NULL
   AND OBJECT_ID(N'[dbo].[Topping]', N'U') IS NOT NULL
   AND OBJECT_ID(N'[dbo].[ChiTietGioHang_Topping]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ChiTietGioHang_Topping]
    (
        [MaChiTietGioHang] BIGINT NOT NULL,
        [MaTopping] INT NOT NULL,
        [SoLuong] INT NOT NULL CONSTRAINT [DF_ChiTietGioHang_Topping_SoLuong] DEFAULT ((1)),
        [DonGia] DECIMAL(18, 2) NOT NULL,
        CONSTRAINT [PK_ChiTietGioHang_Topping] PRIMARY KEY ([MaChiTietGioHang], [MaTopping]),
        CONSTRAINT [FK_ChiTietGioHang_Topping_ChiTietGioHang] FOREIGN KEY ([MaChiTietGioHang])
            REFERENCES [dbo].[ChiTietGioHang] ([MaChiTietGioHang]) ON DELETE CASCADE,
        CONSTRAINT [FK_ChiTietGioHang_Topping_Topping] FOREIGN KEY ([MaTopping])
            REFERENCES [dbo].[Topping] ([MaTopping])
    );
END;

IF OBJECT_ID(N'[dbo].[ChiTietDonHang]', N'U') IS NOT NULL
   AND OBJECT_ID(N'[dbo].[Topping]', N'U') IS NOT NULL
   AND OBJECT_ID(N'[dbo].[ChiTietDonHang_Topping]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ChiTietDonHang_Topping]
    (
        [MaChiTietDonHang] BIGINT NOT NULL,
        [MaTopping] INT NOT NULL,
        [TenTopping] NVARCHAR(100) NOT NULL,
        [SoLuong] INT NOT NULL CONSTRAINT [DF_ChiTietDonHang_Topping_SoLuong] DEFAULT ((1)),
        [DonGia] DECIMAL(18, 2) NOT NULL,
        CONSTRAINT [PK_ChiTietDonHang_Topping] PRIMARY KEY ([MaChiTietDonHang], [MaTopping]),
        CONSTRAINT [FK_ChiTietDonHang_Topping_ChiTietDonHang] FOREIGN KEY ([MaChiTietDonHang])
            REFERENCES [dbo].[ChiTietDonHang] ([MaChiTietDonHang]) ON DELETE CASCADE,
        CONSTRAINT [FK_ChiTietDonHang_Topping_Topping] FOREIGN KEY ([MaTopping])
            REFERENCES [dbo].[Topping] ([MaTopping])
    );
END;

IF OBJECT_ID(N'[dbo].[TrangThaiDonHang]', N'U') IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM [dbo].[TrangThaiDonHang] WHERE [MaTrangThaiCode] = 'CHO_XAC_NHAN')
        INSERT INTO [dbo].[TrangThaiDonHang] ([MaTrangThaiCode], [TenTrangThai]) VALUES ('CHO_XAC_NHAN', N'Chờ xác nhận');

    IF NOT EXISTS (SELECT 1 FROM [dbo].[TrangThaiDonHang] WHERE [MaTrangThaiCode] = 'DANG_PHA')
        INSERT INTO [dbo].[TrangThaiDonHang] ([MaTrangThaiCode], [TenTrangThai]) VALUES ('DANG_PHA', N'Đang pha chế');

    IF NOT EXISTS (SELECT 1 FROM [dbo].[TrangThaiDonHang] WHERE [MaTrangThaiCode] = 'DANG_GIAO')
        INSERT INTO [dbo].[TrangThaiDonHang] ([MaTrangThaiCode], [TenTrangThai]) VALUES ('DANG_GIAO', N'Đang giao');

    IF NOT EXISTS (SELECT 1 FROM [dbo].[TrangThaiDonHang] WHERE [MaTrangThaiCode] = 'HOAN_THANH')
        INSERT INTO [dbo].[TrangThaiDonHang] ([MaTrangThaiCode], [TenTrangThai]) VALUES ('HOAN_THANH', N'Hoàn thành');

    IF NOT EXISTS (SELECT 1 FROM [dbo].[TrangThaiDonHang] WHERE [MaTrangThaiCode] = 'DA_HUY')
        INSERT INTO [dbo].[TrangThaiDonHang] ([MaTrangThaiCode], [TenTrangThai]) VALUES ('DA_HUY', N'Đã hủy');

    UPDATE [dbo].[TrangThaiDonHang] SET [TenTrangThai] = N'Chờ xác nhận' WHERE [MaTrangThaiCode] = 'CHO_XAC_NHAN';
    UPDATE [dbo].[TrangThaiDonHang] SET [TenTrangThai] = N'Đang pha chế' WHERE [MaTrangThaiCode] = 'DANG_PHA';
    UPDATE [dbo].[TrangThaiDonHang] SET [TenTrangThai] = N'Đang giao' WHERE [MaTrangThaiCode] = 'DANG_GIAO';
    UPDATE [dbo].[TrangThaiDonHang] SET [TenTrangThai] = N'Hoàn thành' WHERE [MaTrangThaiCode] = 'HOAN_THANH';
    UPDATE [dbo].[TrangThaiDonHang] SET [TenTrangThai] = N'Đã hủy' WHERE [MaTrangThaiCode] = 'DA_HUY';
END;");
        }
    }
}
