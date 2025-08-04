using Microsoft.EntityFrameworkCore;
using reservation.Models;


var builder = WebApplication.CreateBuilder(args);

// Database context
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Controllers
builder.Services.AddControllersWithViews();

// Zoom API ayarlarý
builder.Services.Configure<ZoomApiSettings>(builder.Configuration.GetSection("ZoomApi"));

// HttpClient ve servisler
builder.Services.AddHttpClient(); // Genel HttpClient




var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
