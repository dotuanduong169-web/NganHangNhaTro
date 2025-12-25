using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NganHangNhaTro.Models
{
    public class NhaTro
    {
        public int Id { get; set; }
        public string TieuDe { get; set; } = string.Empty;
        public string DiaChi { get; set; } = string.Empty;
        public string MoTa { get; set; } = string.Empty;
        public decimal GiaThue { get; set; }
        public double DienTich { get; set; } = 0;
        public bool DaDuyet { get; set; } = false;
        public bool ConTrong { get; set; } = true;

        [Column(TypeName = "decimal(3, 2)")]
        public decimal AverageRating { get; set; } = 0.00m; // Điểm trung bình

        public int RatingCount { get; set; } = 0; // Tổng số lượt đánh giá

        // Khóa ngoại (Quan hệ 1-Nhiều)
        // Một nhà trọ CHỈ thuộc về MỘT User (chủ trọ)
        public string ChuTroId { get; set; } = string.Empty;
        [ForeignKey("ChuTroId")]
        public virtual User ChuTro { get; set; } = null!;
        public virtual ICollection<DanhGia> DanhGias { get; set; } = new List<DanhGia>();
        public virtual ICollection<HinhAnh> HinhAnhs { get; set; } = new List<HinhAnh>();
    }
}