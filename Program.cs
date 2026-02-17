using SchoolManagementSystem.Repositories.Interfaces;
using SchoolManagementSystem.Repositories.Implementations;
using SchoolManagementSystem.Services.Interfaces;
using SchoolManagementSystem.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Students}/{action=Login}/{id?}");

app.Run();
