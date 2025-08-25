

using Microsoft.EntityFrameworkCore;
using reservatione.Models;
using reservatione.Services;

var builder = WebApplication.CreateBuilder(args);

// Database context
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Controllers
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<EmailService>();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
// Zoom API ayarlarý
builder.Services.Configure<ZoomApiSettings>(builder.Configuration.GetSection("ZoomApi"));

// HttpClient ve servisler
builder.Services.AddHttpClient(); // Genel HttpClient
builder.Services.AddHttpClient<ZoomService>(); // ZoomService için özel HttpClient

// Servis kayýtlarý
builder.Services.AddScoped<IZoomService, ZoomService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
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