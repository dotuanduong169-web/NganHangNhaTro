using NganHangNhaTro.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NganHangNhaTro.Models
{
    public class DanhGia
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string NoiDung { get; set; } = string.Empty;

        [Range(1, 5)]
        public int XepHang { get; set; } // 1-5 sao

        public DateTime NgayDang { get; set; } = DateTime.Now;

        // true = Bị Admin ẩn, false = Hiển thị
        public bool bDisabled { get; set; } = false;

        // Khóa ngoại tới Nhà Trọ
        public int NhaTroId { get; set; }
        public virtual NhaTro NhaTro { get; set; } = null!;

        // Khóa ngoại tới Người Dùng (Người Thuê)
        public string UserId { get; set; } = string.Empty;
        public virtual User NguoiDung { get; set; } = null!;
    }
}