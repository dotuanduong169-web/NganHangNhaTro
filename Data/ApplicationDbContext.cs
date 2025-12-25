using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NganHangNhaTro.Models;

namespace NganHangNhaTro.Data
{
    public class ApplicationDbContext : IdentityDbContext<User> 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // public DbSet<User> Users { get; set; } 
        public DbSet<NhaTro> NhaTros { get; set; }
        public DbSet<DanhGia> DanhGias { get; set; }
        public DbSet<HinhAnh> HinhAnhs { get; set; }
        public DbSet<TinDaLuu> TinDaLuus { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<NhaTro>()
                .HasOne(n => n.ChuTro)
                .WithMany(u => u.NhaTrosDaDang)
                .HasForeignKey(n => n.ChuTroId)
                .HasPrincipalKey(u => u.Id); 
                
            modelBuilder.Entity<DanhGia>()
                .HasOne(d => d.NhaTro) // Một đánh giá thuộc về 1 nhà trọ
                .WithMany(n => n.DanhGias) // Một nhà trọ có nhiều đánh giá (chúng ta ko cần DbSet bên NhaTro)
                .HasForeignKey(d => d.NhaTroId)
                .OnDelete(DeleteBehavior.Cascade); // Xóa nhà trọ thì xóa luôn đánh giá

            modelBuilder.Entity<DanhGia>()
                .HasOne(d => d.NguoiDung) // Một đánh giá thuộc về 1 user
                .WithMany() // Một user có nhiều đánh giá (ko cần DbSet bên User)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<HinhAnh>()
                .HasOne(h => h.NhaTro) // Một Hình Ảnh thuộc về 1 Nhà Trọ
                .WithMany(n => n.HinhAnhs) // Một Nhà Trọ có nhiều Hình Ảnh
                .HasForeignKey(h => h.NhaTroId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<TinDaLuu>()
                .HasOne(t => t.NguoiDung)
                .WithMany() // Một User có thể lưu nhiều tin (ko cần List ở User.cs)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade); // Xóa User thì xóa luôn tin đã lưu

            modelBuilder.Entity<TinDaLuu>()
                .HasOne(t => t.NhaTro)
                .WithMany() // Một NhaTro có thể được lưu bởi nhiều User
                .HasForeignKey(t => t.NhaTroId)
                .OnDelete(DeleteBehavior.Cascade); // Xóa Nhà Trọ thì xóa luôn

            // Đảm bảo 1 User chỉ lưu 1 Tin 1 lần
            modelBuilder.Entity<TinDaLuu>()
                .HasIndex(t => new { t.UserId, t.NhaTroId })
                .IsUnique();
        }
    }
}