using Application.NhanViens;
using Application.Persistence;
using Microsoft.EntityFrameworkCore; // Add this using directive
using PMS_Tri_Blazor.Components;
using PMS_Tri_Blazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor Server .NET 8
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

// HttpClient gọi API
builder.Services.AddScoped(sp =>
{
    return new HttpClient
    {
        BaseAddress = new Uri("https://localhost:7273/")
    };
});

// Đăng ký Service
builder.Services.AddScoped<NhanVienDaiThanhService>();
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetNhanVienDaiThanhQuery).Assembly));
builder.Services.AddDbContext<AppDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();