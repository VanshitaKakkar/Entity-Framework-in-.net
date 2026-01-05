using EntityFrameMVC.Data;
using EntityFrameMVC.Helper; // Your DbContext namespace
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ Add services to the container
builder.Services.AddControllersWithViews();

// 2️⃣ Configure DbContext for MySQL 
// Register this db context with Dependency Injection so you can inject it in controllers/services.
builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("StudentPortal"), 
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("StudentPortal"))
    ));

builder.Services.AddAutoMapper(typeof(StudentMapper));

var app = builder.Build();

// 3️⃣ Auto-create database & tables (like Hibernate hbm2ddl.auto=update)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();
    db.Database.EnsureCreated();
}

// 4️⃣ Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// 5️⃣ Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();