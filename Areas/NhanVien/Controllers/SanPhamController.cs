using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using DACN.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DACN.Areas.NhanVien.Controllers
{
    [Area("NhanVien")]
    public class SanPhamController : NhanVienControllerBase
    {
        private static readonly string[] AnhSanPhamChoPhep = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        private readonly IWebHostEnvironment environment;

        public SanPhamController(IWebHostEnvironment environment)
        {
            this.environment = environment;
        }

        public async Task<IActionResult> Index(int? danhMuc = null, string? keyword = null)
        {
            if (!await PrepareStaffLayoutAsync())
            {
                return RedirectToStaffLogin("/NhanVien/SanPham");
            }

            var db = Db;
            if (db != null)
            {
                var query = db.SanPhams
                    .AsNoTracking()
                    .Include(item => item.DanhMuc)
                    .Include(item => item.SanPhamKichCos)
                        .ThenInclude(item => item.KichCo)
                    .Include(item => item.SanPhamToppings)
                        .ThenInclude(item => item.Topping)
                    .AsQueryable();

                if (danhMuc.HasValue)
                {
                    query = query.Where(item => item.MaDanhMuc == danhMuc.Value);
                }

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    var normalizedKeyword = keyword.Trim();
                    query = query.Where(item =>
                        item.TenSanPham.Contains(normalizedKeyword) ||
                        item.DuongDan.Contains(normalizedKeyword) ||
                        (item.ThuongHieu != null && item.ThuongHieu.Contains(normalizedKeyword)));
                }

                ViewBag.SanPhams = await query
                    .OrderByDescending(item => item.NgayTao)
                    .Take(120)
                    .ToListAsync();
                ViewBag.DanhMucs = await db.DanhMucs
                    .AsNoTracking()
                    .OrderBy(item => item.ThuTuHienThi)
                    .ThenBy(item => item.TenDanhMuc)
                    .ToListAsync();
                ViewBag.DanhMuc = danhMuc;
                ViewBag.Keyword = keyword;
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Luu(
            long? maSanPham,
            int maDanhMuc,
            string tenSanPham,
            string? duongDan,
            decimal giaGoc,
            string? moTa,
            string? hinhAnh,
            IFormFile? anhSanPham,
            string? thuongHieu,
            bool conBan,
            bool laSanPhamNoiBat)
        {
            if (!await PrepareStaffLayoutAsync())
            {
                return RedirectToStaffLogin("/NhanVien/SanPham");
            }

            var db = Db;
            if (db == null)
            {
                TempData["NhanVienToast"] = "Không thể lưu sản phẩm.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(tenSanPham) || giaGoc < 0)
            {
                TempData["NhanVienToast"] = "Vui lòng nhập tên sản phẩm và giá hợp lệ.";
                return RedirectToAction("Index");
            }

            var danhMucTonTai = await db.DanhMucs
                .AsNoTracking()
                .AnyAsync(item => item.MaDanhMuc == maDanhMuc);
            if (!danhMucTonTai)
            {
                TempData["NhanVienToast"] = "Danh mục không tồn tại.";
                return RedirectToAction("Index");
            }

            var slug = TaoDuongDan(string.IsNullOrWhiteSpace(duongDan) ? tenSanPham : duongDan);
            var trungDuongDan = await db.SanPhams
                .AsNoTracking()
                .AnyAsync(item =>
                    item.DuongDan == slug &&
                    (!maSanPham.HasValue || item.MaSanPham != maSanPham.Value));
            if (trungDuongDan)
            {
                TempData["NhanVienToast"] = "Đường dẫn sản phẩm đã tồn tại.";
                return RedirectToAction("Index");
            }

            SanPham? sanPham = null;
            if (maSanPham.HasValue && maSanPham.Value > 0)
            {
                sanPham = await db.SanPhams.FirstOrDefaultAsync(item => item.MaSanPham == maSanPham.Value);
                if (sanPham == null)
                {
                    return NotFound();
                }
            }

            var taoMoi = sanPham == null;
            if (sanPham == null)
            {
                sanPham = new SanPham
                {
                    NgayTao = DateTime.Now
                };
                db.SanPhams.Add(sanPham);
            }
            else
            {
                sanPham.NgayCapNhat = DateTime.Now;
            }

            sanPham.MaDanhMuc = maDanhMuc;
            sanPham.TenSanPham = tenSanPham.Trim();
            sanPham.DuongDan = slug;
            sanPham.MoTa = string.IsNullOrWhiteSpace(moTa) ? null : moTa.Trim();
            sanPham.ThuongHieu = string.IsNullOrWhiteSpace(thuongHieu) ? null : thuongHieu.Trim();
            sanPham.GiaGoc = Math.Max(0m, giaGoc);
            sanPham.ConBan = conBan;
            sanPham.LaSanPhamNoiBat = laSanPhamNoiBat;

            try
            {
                var duongDanAnh = await LuuAnhSanPhamAsync(anhSanPham, slug);
                if (!string.IsNullOrWhiteSpace(duongDanAnh))
                {
                    sanPham.HinhAnh = duongDanAnh;
                }
                else if (!string.IsNullOrWhiteSpace(hinhAnh))
                {
                    sanPham.HinhAnh = hinhAnh.Trim();
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["NhanVienToast"] = ex.Message;
                return RedirectToAction("Index");
            }

            await db.SaveChangesAsync();
            if (taoMoi)
            {
                var kichCoIds = await db.KichCos
                    .AsNoTracking()
                    .Select(item => item.MaKichCo)
                    .ToListAsync();
                foreach (var maKichCo in kichCoIds)
                {
                    db.SanPhamKichCos.Add(new SanPhamKichCo
                    {
                        MaSanPham = sanPham.MaSanPham,
                        MaKichCo = maKichCo,
                        ConBan = true
                    });
                }

                await db.SaveChangesAsync();
            }

            TempData["NhanVienToast"] = maSanPham.HasValue ? "Đã cập nhật sản phẩm." : "Đã thêm sản phẩm.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhat(long maSanPham, decimal giaGoc, bool conBan, bool laSanPhamNoiBat)
        {
            if (!await PrepareStaffLayoutAsync())
            {
                return RedirectToStaffLogin("/NhanVien/SanPham");
            }

            var db = Db;
            if (db == null)
            {
                TempData["NhanVienToast"] = "Không thể cập nhật sản phẩm.";
                return RedirectToAction("Index");
            }

            var sanPham = await db.SanPhams.FirstOrDefaultAsync(item => item.MaSanPham == maSanPham);
            if (sanPham == null)
            {
                return NotFound();
            }

            sanPham.GiaGoc = Math.Max(0m, giaGoc);
            sanPham.ConBan = conBan;
            sanPham.LaSanPhamNoiBat = laSanPhamNoiBat;
            sanPham.NgayCapNhat = DateTime.Now;
            await db.SaveChangesAsync();

            TempData["NhanVienToast"] = "Đã cập nhật sản phẩm.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(long maSanPham)
        {
            if (!await PrepareStaffLayoutAsync())
            {
                return RedirectToStaffLogin("/NhanVien/SanPham");
            }

            var db = Db;
            if (db == null)
            {
                TempData["NhanVienToast"] = "Không thể xóa sản phẩm.";
                return RedirectToAction("Index");
            }

            var sanPham = await db.SanPhams.FirstOrDefaultAsync(item => item.MaSanPham == maSanPham);
            if (sanPham == null)
            {
                TempData["NhanVienToast"] = "Sản phẩm không tồn tại.";
                return RedirectToAction("Index");
            }

            var dangDuocSuDung =
                await db.ChiTietDonHangs.AsNoTracking().AnyAsync(item => item.MaSanPham == maSanPham) ||
                await db.ChiTietGioHangs.AsNoTracking().AnyAsync(item => item.MaSanPham == maSanPham) ||
                await db.DanhGias.AsNoTracking().AnyAsync(item => item.MaSanPham == maSanPham) ||
                await db.SanPhamYeuThichs.AsNoTracking().AnyAsync(item => item.MaSanPham == maSanPham) ||
                await db.CongThucSanPhams.AsNoTracking().AnyAsync(item => item.MaSanPham == maSanPham);

            if (dangDuocSuDung)
            {
                sanPham.ConBan = false;
                sanPham.LaSanPhamNoiBat = false;
                sanPham.NgayCapNhat = DateTime.Now;
                await db.SaveChangesAsync();

                TempData["NhanVienToast"] = "Sản phẩm đã có dữ liệu liên quan nên đã được ẩn khỏi menu thay vì xóa hẳn.";
                return RedirectToAction("Index");
            }

            db.SanPhamKichCos.RemoveRange(db.SanPhamKichCos.Where(item => item.MaSanPham == maSanPham));
            db.SanPhamToppings.RemoveRange(db.SanPhamToppings.Where(item => item.MaSanPham == maSanPham));
            db.SanPhams.Remove(sanPham);
            await db.SaveChangesAsync();

            TempData["NhanVienToast"] = "Đã xóa sản phẩm.";
            return RedirectToAction("Index");
        }

        private async Task<string?> LuuAnhSanPhamAsync(IFormFile? anhSanPham, string slug)
        {
            if (anhSanPham == null || anhSanPham.Length == 0)
            {
                return null;
            }

            var extension = Path.GetExtension(anhSanPham.FileName).ToLowerInvariant();
            if (!AnhSanPhamChoPhep.Contains(extension))
            {
                throw new InvalidOperationException("Chỉ hỗ trợ ảnh .jpg, .jpeg, .png, .webp hoặc .gif.");
            }

            if (anhSanPham.Length > 5 * 1024 * 1024)
            {
                throw new InvalidOperationException("Ảnh sản phẩm không được vượt quá 5MB.");
            }

            var webRoot = string.IsNullOrWhiteSpace(environment.WebRootPath)
                ? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")
                : environment.WebRootPath;
            var folder = Path.Combine(webRoot, "Images");
            Directory.CreateDirectory(folder);

            var fileName = $"{slug}-{DateTime.Now:yyyyMMddHHmmssfff}{extension}";
            var fullPath = Path.Combine(folder, fileName);

            await using var stream = System.IO.File.Create(fullPath);
            await anhSanPham.CopyToAsync(stream);

            return $"/Images/{fileName}";
        }

        private static string TaoDuongDan(string value)
        {
            var normalized = value.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();
            foreach (var character in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(character);
                }
            }

            var slug = builder.ToString().Normalize(NormalizationForm.FormC).Replace("đ", "d");
            slug = Regex.Replace(slug, "[^a-z0-9]+", "-").Trim('-');
            return string.IsNullOrWhiteSpace(slug) ? $"san-pham-{DateTime.Now:yyyyMMddHHmmss}" : slug;
        }
    }
}
