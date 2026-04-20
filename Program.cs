using Microsoft.EntityFrameworkCore;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);

// 👉 Add services
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

// 👉 DB (CHỌN 1 trong 2)

// ✔ Cách 1: SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// ✔ Cách 2: InMemory (dễ chạy)
// builder.Services.AddDbContext<AppDbContext>(options =>
//     options.UseInMemoryDatabase("TestDB"));

// 👉 OpenAI
builder.Services.AddSingleton(new OpenAIClient(
    builder.Configuration["OpenAI:ApiKey"]
));

// 👉 Build app
var app = builder.Build();

// 👉 Seed data (PHẢI đặt sau build)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Users.Any())
    {
        db.Users.Add(new User { Username = "123", Password = "abc" });
        db.Products.Add(new Product { Name = "Gạo", Quantity = 5, SoldPerDay = 2 });
        db.Products.Add(new Product { Name = "Nước", Quantity = 20, SoldPerDay = 3 });
        db.SaveChanges();
    }
}

// 👉 Middleware
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// 👉 Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// 👉 Run
app.Run();

