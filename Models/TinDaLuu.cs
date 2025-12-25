using NganHangNhaTro.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NganHangNhaTro.Models
{
    public class TinDaLuu
    {
        [Key]
        public int Id { get; set; }

        // Khóa ngoại tới Người Thuê
        [Required]
        public string UserId { get; set; } = string.Empty;
        [ForeignKey("UserId")]
        public virtual User NguoiDung { get; set; } = null!;

        // Khóa ngoại tới Nhà Trọ
        [Required]
        public int NhaTroId { get; set; }
        [ForeignKey("NhaTroId")]
        public virtual NhaTro NhaTro { get; set; } = null!;
    }
}