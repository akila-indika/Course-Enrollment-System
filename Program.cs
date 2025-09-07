using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Create database automatically (for demo). For production, switch to migrations.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
    if (!db.Students.Any())
    {
        var s1 = new Student { Name = "Aki Indika", Email = "aki@example.com" };
        var s2 = new Student { Name = "Ravindra", Email = "ravi@example.com" };
        var c1 = new Course { Title = "Introduction to .NET", Credits = 3 };
        var c2 = new Course { Title = "Database Basics", Credits = 2 };
        db.Students.AddRange(s1, s2);
        db.Courses.AddRange(c1, c2);
        db.Enrollments.Add(new Enrollment { Student = s1, Course = c1 });
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
