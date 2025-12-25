using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace NganHangNhaTro.Models
{
    public class User : IdentityUser
    {
        //public int Id { get; set; }
        public string HoTen { get; set; } = string.Empty;
        //public string SoDienThoai { get; set; }
        //public string MatKhau { get; set; } // Sẽ mã hóa sau
        //public string Role { get; set; } = "NguoiThue"; // "NguoiThue" hoặc "ChuTro"

        // Quan hệ: Một User (chủ trọ) có thể đăng nhiều nhà trọ
        public virtual ICollection<NhaTro> NhaTrosDaDang { get; set; } = new List<NhaTro>();
    }
}