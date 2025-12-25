using Microsoft.EntityFrameworkCore;
using NganHangNhaTro.Data;
using NganHangNhaTro.Models;
using Microsoft.AspNetCore.Identity;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Cấu hình cả DbContext VÀ Identity CÙNG MỘT LÚC
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString)); // <-- ĐÃ SỬA SANG SQLITE

builder.Services.AddDefaultIdentity<User>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");
// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        // Ép server luôn trả về JSON dạng camelCase (chữ thường)
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Kiểm tra xem Role "ChuTro" đã tồn tại chưa
        if (!await roleManager.RoleExistsAsync("ChuTro"))
        {
            await roleManager.CreateAsync(new IdentityRole("ChuTro"));
            logger.LogInformation("Đã tạo role ChuTro.");
        }

        // Kiểm tra xem Role "NguoiThue" đã tồn tại chưa
        if (!await roleManager.RoleExistsAsync("NguoiThue"))
        {
            await roleManager.CreateAsync(new IdentityRole("NguoiThue"));
            logger.LogInformation("Đã tạo role NguoiThue.");
        }

        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            logger.LogInformation("Đã tạo role Admin.");
        }
        var userManager = services.GetRequiredService<UserManager<User>>();
        string adminEmail = "Admin@gmail.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser != null)
        {
            // Gán role "Admin" cho user này
            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                logger.LogInformation("Đã gán role Admin cho " + adminEmail);
            }
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Có lỗi xảy ra khi gieo mầm Roles.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapRazorPages();

app.Run();
