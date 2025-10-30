using ktra.Data;
using ktra.Repositories;
using ktra.Repositories.Interfaces;
using ktra.Services;
using ktra.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ====================
// 1?? K?T N?I DATABASE
// ====================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =======================================
// 2?? ??NG KÝ CÁC SERVICE & REPOSITORY (DI)
// =======================================
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// =======================================
// 3?? C?U HÌNH MVC + RAZOR VIEW
// =======================================
builder.Services.AddControllersWithViews()
    .AddRazorRuntimeCompilation(); // Cho phép s?a View mà không c?n rebuild

var app = builder.Build();

// =======================================
// 4?? MIDDLEWARE PIPELINE
// =======================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// =======================================
// 5?? ??NH TUY?N M?C ??NH
// =======================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

app.Run();
