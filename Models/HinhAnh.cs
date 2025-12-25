using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NganHangNhaTro.Models
{
    public class HinhAnh
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Url { get; set; } = string.Empty;

        // Khóa ngoại liên kết tới Nhà Trọ
        public int NhaTroId { get; set; }
        [ForeignKey("NhaTroId")]
        public virtual NhaTro NhaTro { get; set; } = null!;
    }
}