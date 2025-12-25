using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NganHangNhaTro.Data;
using NganHangNhaTro.Models;

namespace NganHangNhaTro.Controllers
{
    [Authorize(Roles = "Admin")] // Chỉ Admin được vào
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Hiển thị các tin CHƯA DUYỆT
        public async Task<IActionResult> Index()
        {
            var tinChoDuyet = await _context.NhaTros
                .Where(n => n.DaDuyet == false)
                .Include(n => n.ChuTro)
                .ToListAsync();
                
            return View(tinChoDuyet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var nhaTro = await _context.NhaTros.FindAsync(id);
            if (nhaTro == null)
            {
                return NotFound();
            }

            nhaTro.DaDuyet = true; // Đổi trạng thái
            _context.Update(nhaTro);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index)); // Tải lại trang
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var nhaTro = await _context.NhaTros.FindAsync(id);
            if (nhaTro != null)
            {
                _context.NhaTros.Remove(nhaTro);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaBinhLuan(int id) // 'id' này là ID của DanhGia
        {
            var binhLuan = await _context.DanhGias.FindAsync(id);
            if (binhLuan == null)
            {
                return Json(new { success = false, message = "Không tìm thấy bình luận." });
            }

            _context.DanhGias.Remove(binhLuan);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Đã xóa bình luận." });
        }

        //(AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleDanhGiaStatus(int id) // 'id' này là ID của DanhGia
        {
            var binhLuan = await _context.DanhGias.FindAsync(id);
            if (binhLuan == null)
            {
                return Json(new { success = false, message = "Không tìm thấy bình luận." });
            }

            // Lật ngược trạng thái
            binhLuan.bDisabled = !binhLuan.bDisabled;
            
            _context.Update(binhLuan);
            await _context.SaveChangesAsync();

            // Trả về trạng thái mới để JS cập nhật UI
            return Json(new { 
                success = true, 
                newStatus = binhLuan.bDisabled, // true (đã ẩn) hoặc false (đã hiện)
                buttonText = binhLuan.bDisabled ? "Hiện (Admin)" : "Ẩn (Admin)"
            });
        }
    }
}