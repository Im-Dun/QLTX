using Microsoft.EntityFrameworkCore;
using QLTX.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký Controller cho API
builder.Services.AddControllers();

// 2. Đăng ký Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Sao chép phần này vào cấu hình Program.cs
// Cấu hình Cookie Authentication -> Nếu không có Cookie xác thực
// --> Chuyển sang đường dẫn đăng nhập --> /Account/Login
builder.Services.AddAuthentication("MyCookie2")  // ← Đổi từ "MyCookie" sang "MyCookie2"
    .AddCookie("MyCookie2", options =>            // ← Đổi từ "MyCookie" sang "MyCookie2"
    {
        options.LoginPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
        options.SlidingExpiration = true;  // Tự động gia hạn
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Copy phần này
// Đăng ký sử dụng xác thực
// Thứ tự quan trọng: Authentication → Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
