using Microsoft.AspNetCore.Mvc;
using NganHangNhaTro.Models;
using System.Diagnostics;
using NganHangNhaTro.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Threading.Tasks;

namespace NganHangNhaTro.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, UserManager<User> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
        }

        // GET: /Home/Index
        public async Task<IActionResult> Index(
            string? tinh, 
            string? tuKhoa, 
            decimal? giaTu, decimal? giaDen, 
            double? dienTichTu, double? dienTichDen)
        {
            // Validation cho tuKhoa (Req 2.1)
            bool searchKeywordIsValid = true;
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                if (tuKhoa.Length < 3)
                {
                    ViewData["SearchError"] = "Lỗi: Từ khóa phải có ít nhất 3 ký tự.";
                    searchKeywordIsValid = false;
                }
                else if (tuKhoa.Any(char.IsDigit))
                {
                    ViewData["SearchError"] = "Lỗi: Từ khóa không được chứa chữ số.";
                    searchKeywordIsValid = false;
                }
            }

            var query = _context.NhaTros
                                .Include(n => n.ChuTro)
                                .Include(n => n.HinhAnhs)
                                .Include(n => n.DanhGias)
                                .Where(n => n.DaDuyet == true && n.ConTrong == true);

            if (!string.IsNullOrEmpty(tinh)) query = query.Where(n => n.DiaChi.Contains(tinh));
            
            if (searchKeywordIsValid && !string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(n => n.TieuDe.Contains(tuKhoa) || n.MoTa.Contains(tuKhoa));
            }

            if (giaTu.HasValue) query = query.Where(n => n.GiaThue >= giaTu.Value);
            if (giaDen.HasValue) query = query.Where(n => n.GiaThue <= giaDen.Value);
            if (dienTichTu.HasValue) query = query.Where(n => n.DienTich >= dienTichTu.Value);
            if (dienTichDen.HasValue) query = query.Where(n => n.DienTich <= dienTichDen.Value);

            var tinDaLuu = new HashSet<int>();
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("NguoiThue"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    tinDaLuu = await _context.TinDaLuus.Where(t => t.UserId == user.Id).Select(t => t.NhaTroId).ToHashSetAsync();
                }
            }
            ViewBag.TinDaLuu = tinDaLuu;

            ViewData["Tinh"] = tinh;
            ViewData["TuKhoa"] = tuKhoa;
            ViewData["GiaTu"] = giaTu;
            ViewData["GiaDen"] = giaDen;
            ViewData["DienTichTu"] = dienTichTu;
            ViewData["DienTichDen"] = dienTichDen;

            // Chỉ tính điểm của các bình luận KHÔNG bị ẩn (Req 2.2)
            var nhaTros = await query
                .OrderByDescending(n => n.DanhGias.Any(d => !d.bDisabled) 
                    ? n.DanhGias.Where(d => !d.bDisabled).Average(d => d.XepHang) 
                    : 0)
                .ThenByDescending(n => n.Id)
                .ToListAsync();
            
            return View(nhaTros);
        }

        // GET: /Home/ChiTietNhaTro/5
        public async Task<IActionResult> ChiTietNhaTro(int? id)
        {
            if (id == null) return NotFound();

            var nhaTro = await _context.NhaTros
                .Include(n => n.ChuTro)
                .Include(n => n.DanhGias.OrderByDescending(d => d.NgayDang))
                    .ThenInclude(d => d.NguoiDung)
                .Include(n => n.HinhAnhs)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (nhaTro == null) return NotFound();

            return View(nhaTro);
        }

        [HttpPost]
        [Authorize(Roles = "NguoiThue, Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemDanhGia([FromBody] BinhLuanRequest request)
        {
            if (!ModelState.IsValid) return Json(new { success = false, message = "Lỗi dữ liệu." });

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false, message = "Chưa đăng nhập." });

            var dg = new DanhGia { NhaTroId = request.NhaTroId, NoiDung = request.NoiDung, XepHang = request.XepHang, UserId = user.Id, NgayDang = DateTime.Now, bDisabled = false };
            _context.DanhGias.Add(dg);
            await _context.SaveChangesAsync();

            return Json(new { success = true, data = new { id = dg.Id, noiDung = dg.NoiDung, ngayDang = dg.NgayDang.ToString("dd/MM/yyyy"), hoTen = user.HoTen, xepHang = dg.XepHang } });
        }

        [HttpPost]
        [Authorize(Roles = "NguoiThue")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLuuTin(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Json(new { success = false });

            var exist = await _context.TinDaLuus.FirstOrDefaultAsync(t => t.NhaTroId == id && t.UserId == user.Id);
            if (exist == null) {
                _context.TinDaLuus.Add(new TinDaLuu { NhaTroId = id, UserId = user.Id });
                await _context.SaveChangesAsync();
                return Json(new { success = true, daLuu = true });
            }
            _context.TinDaLuus.Remove(exist);
            await _context.SaveChangesAsync();
            return Json(new { success = true, daLuu = false });
        }

        [Authorize(Roles = "NguoiThue")]
        public async Task<IActionResult> TinDaLuu()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var list = await _context.TinDaLuus.Where(t => t.UserId == user.Id)
                .Include(t => t.NhaTro).ThenInclude(n => n.ChuTro)
                .Include(t => t.NhaTro).ThenInclude(n => n.HinhAnhs)
                .Select(t => t.NhaTro).OrderByDescending(n => n.Id).ToListAsync();

            return View(list);
        }
    }

    public class BinhLuanRequest
    {
        public int NhaTroId { get; set; }
        public string NoiDung { get; set; } = "";
        public int XepHang { get; set; }
    }
}