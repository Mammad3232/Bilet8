using Bilet1.DAL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer("Server=TITAN12\\SQLEXPRESS;Database=Bilet1;Trusted_Connection=True;TrustServerCertificate=true;");
});
var app = builder.Build();
app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}"
          );
app.UseStaticFiles();

app.Run();
