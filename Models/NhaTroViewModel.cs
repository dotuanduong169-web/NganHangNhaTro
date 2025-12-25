using System.ComponentModel.DataAnnotations;

namespace NganHangNhaTro.Models // Hoặc .ViewModels
{
    public class NhaTroViewModel
    {
        // Các trường dữ liệu từ form
        [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
        public string TieuDe { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
        public string DiaChi { get; set; } = string.Empty;

        public string MoTa { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập giá thuê")]
        [Range(1, double.MaxValue, ErrorMessage = "Giá thuê phải lớn hơn 0")]
        public decimal GiaThue { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập diện tích")]
        [Range(5, 1000, ErrorMessage = "Diện tích không hợp lệ (5m² - 1000m²)")]
         public double DienTich { get; set; }

        // Trường để "bắt" các file upload
        public List<IFormFile>? HinhAnhFiles { get; set; } 
    }
}