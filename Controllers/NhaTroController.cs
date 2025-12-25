using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NganHangNhaTro.Data;
using NganHangNhaTro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Hosting;

namespace NganHangNhaTro.Controllers
{
    [Authorize(Roles = "ChuTro, Admin")]
    public class NhaTroController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public NhaTroController(ApplicationDbContext context, UserManager<User> userManager, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _userManager = userManager;
        _webHostEnvironment = webHostEnvironment;
    }

        // GET: NhaTro
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Challenge(); // Bắt đăng nhập lại
            }
            // Bắt đầu truy vấn
            var query = _context.NhaTros.Include(n => n.ChuTro).AsQueryable();
            if (User.IsInRole("Admin"))
            {
            }
            
            else if (User.IsInRole("ChuTro"))
            {
                query = query.Where(n => n.ChuTroId == currentUser.Id);
            }
            var model = await query.OrderByDescending(n => n.Id).ToListAsync();
            return View(model);
        }

        public async Task<IActionResult> Search(string searchTerm)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();
            // Bắt đầu truy vấn
            var query = _context.NhaTros.Include(n => n.ChuTro).AsQueryable();
            if (User.IsInRole("Admin"))
            {
            }
            
            else if (User.IsInRole("ChuTro"))
            {
                query = query.Where(n => n.ChuTroId == currentUser.Id);
            }

            // Nếu có từ khóa tìm kiếm
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(n => 
                    n.TieuDe.Contains(searchTerm) || 
                    n.DiaChi.Contains(searchTerm)
                );
            }

            // Lấy kết quả
            var results = await query.OrderByDescending(n => n.Id).ToListAsync();

            // Trả về file Partial View (_NhaTroList.cshtml) với dữ liệu đã lọc
            return PartialView("_NhaTroList", results);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhaTro = await _context.NhaTros
                .Include(n => n.ChuTro)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nhaTro == null)
            {
                return NotFound();
            }

            return View(nhaTro);
        }

        // GET: NhaTro/Create
        public IActionResult Create()
        {
            //ViewData["ChuTroId"] = new SelectList(_context.Users, "Id", "HoTen");
            return View(new NhaTroViewModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        // Nhận ViewModel thay vì NhaTro
        public async Task<IActionResult> Create(NhaTroViewModel viewModel) 
        {
            ModelState.Remove("ChuTro");
            // Xóa lỗi HinhAnhFiles nếu không bắt buộc
            ModelState.Remove("HinhAnhFiles"); 

            if (ModelState.IsValid)
            {
                // --- 1. XỬ LÝ LƯU THÔNG TIN NHÀ TRỌ ---

                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser == null) return Challenge();

                // Tạo đối tượng NhaTro (Model thật) từ ViewModel
                var nhaTro = new NhaTro
                {
                    TieuDe = viewModel.TieuDe,
                    DiaChi = viewModel.DiaChi,
                    MoTa = viewModel.MoTa,
                    GiaThue = viewModel.GiaThue,
                    DienTich = viewModel.DienTich,  
                    DaDuyet = false,
                    ConTrong = true, 
                    ChuTroId = currentUser.Id,
                    HinhAnhs = new List<HinhAnh>() // Khởi tạo danh sách ảnh rỗng
                };

                // --- 2. XỬ LÝ LƯU HÌNH ẢNH (NẾU CÓ) ---
                if (viewModel.HinhAnhFiles != null && viewModel.HinhAnhFiles.Count > 0)
                {
                    // Lấy đường dẫn thư mục `wwwroot/uploads`
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");

                    // Tạo thư mục nếu nó chưa tồn tại
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    foreach (var file in viewModel.HinhAnhFiles)
                    {
                        // Tạo tên file duy nhất (để tránh trùng lặp)
                        string uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        // Lưu file vào thư mục
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        // Thêm đường dẫn (Url) vào CSDL
                        nhaTro.HinhAnhs.Add(new HinhAnh 
                        { 
                            Url = "/uploads/" + uniqueFileName // Lưu đường dẫn tương đối
                        });
                    }
                }

                // --- 3. LƯU TẤT CẢ VÀO DATABASE ---
                _context.Add(nhaTro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Nếu Model không hợp lệ, trả lại View với dữ liệu đã nhập
            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAvailability(int id)
        {
            // 1. Tìm nhà trọ
            var nhaTro = await _context.NhaTros.FindAsync(id);
            if (nhaTro == null)
            {
                return Json(new { success = false, message = "Không tìm thấy tin." });
            }

            // 2. Kiểm tra xem đúng là chủ của tin này không
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                // Nếu không tìm thấy user, trả về lỗi
                return Json(new { success = false, message = "Không tìm thấy người dùng." });
            }
            if (nhaTro.ChuTroId != currentUser.Id && !User.IsInRole("Admin"))
            {
                return Json(new { success = false, message = "Bạn không có quyền." });
            }

            // 3. Lật trạng thái
            nhaTro.ConTrong = !nhaTro.ConTrong;

            // 4. Lưu lại
            _context.Update(nhaTro);
            await _context.SaveChangesAsync();

            // 5. Trả về kết quả
            string newStatus = nhaTro.ConTrong ? "Còn trống" : "Đã cho thuê";
            string buttonText = nhaTro.ConTrong ? "Ẩn tin (Đã thuê)" : "Hiện tin (Còn trống)";

            return Json(new { 
                success = true, 
                newStatus = newStatus, 
                buttonText = buttonText 
            });
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhaTro = await _context.NhaTros.FindAsync(id);
            if (nhaTro == null)
            {
                return NotFound();
            }
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Challenge(); // Bắt đăng nhập lại
            }
            if (nhaTro.ChuTroId != currentUser.Id && !User.IsInRole("Admin"))
            {
                return Forbid(); // Cấm truy cập
            }
            ViewData["ChuTroId"] = new SelectList(_context.Users, "Id", "HoTen", nhaTro.ChuTroId);
            return View(nhaTro);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TieuDe,DiaChi,MoTa,GiaThue,DienTich,DaDuyet,ConTrong,ChuTroId")] NhaTro nhaTroDataFromForm)
        {
            if (id != nhaTroDataFromForm.Id)
            {
                return NotFound();
            }

            // 1. Lấy dữ liệu GỐC từ CSDL
            var nhaTroToUpdate = await _context.NhaTros.FindAsync(id);
            if (nhaTroToUpdate == null)
            {
                return NotFound();
            }

            // 2. Kiểm tra quyền sở hữu
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Challenge(); // Bắt đăng nhập lại
            }
            if (nhaTroToUpdate.ChuTroId != currentUser.Id && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            // 3. Cập nhật dữ liệu
            ModelState.Remove("ChuTro");
            if (ModelState.IsValid)
            {
                try
                {
                    // Cập nhật các trường mà Chủ Trọ được phép sửa
                    nhaTroToUpdate.TieuDe = nhaTroDataFromForm.TieuDe;
                    nhaTroToUpdate.DiaChi = nhaTroDataFromForm.DiaChi;
                    nhaTroToUpdate.MoTa = nhaTroDataFromForm.MoTa;
                    nhaTroToUpdate.GiaThue = nhaTroDataFromForm.GiaThue;
                    nhaTroToUpdate.DienTich = nhaTroDataFromForm.DienTich;

                    if (User.IsInRole("Admin"))
                    {
                        nhaTroToUpdate.DaDuyet = nhaTroDataFromForm.DaDuyet;
                        nhaTroToUpdate.ConTrong = nhaTroDataFromForm.ConTrong;
                        nhaTroToUpdate.ChuTroId = nhaTroDataFromForm.ChuTroId; 
                    }
                    
                    _context.Update(nhaTroToUpdate);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.NhaTros.Any(e => e.Id == nhaTroToUpdate.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            // Nếu không hợp lệ, tải lại trang Edit
            ViewData["ChuTroId"] = new SelectList(_context.Users, "Id", "HoTen", nhaTroToUpdate.ChuTroId);
            return View(nhaTroDataFromForm);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nhaTro = await _context.NhaTros
                .Include(n => n.ChuTro)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nhaTro == null)
            {
                return NotFound();
            }

            return View(nhaTro);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nhaTro = await _context.NhaTros.FindAsync(id);
            if (nhaTro == null)
            {
                return NotFound();
            }

            // 2. Kiểm tra quyền sở hữu
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Challenge(); // Bắt đăng nhập lại
            }
            if (nhaTro.ChuTroId != currentUser.Id && !User.IsInRole("Admin"))
            {
                return Forbid(); // Trả về lỗi 403 (Cấm)
            }

            // 3. Tiến hành xóa (Bao gồm cả ảnh, đánh giá, tin đã lưu... nhờ CSDL đã thiết lập ON DELETE CASCADE)
            _context.NhaTros.Remove(nhaTro);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NhaTroExists(int id)
        {
            return _context.NhaTros.Any(e => e.Id == id);
        }
    }
}
