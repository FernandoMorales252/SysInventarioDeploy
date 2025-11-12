using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SysInventarioDeploy.Data;
using System.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<InventarioContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Conn")));

//builder.Services.AddDbContext<InventarioContext>(options =>
//    options.UseMySql(builder.Configuration.GetConnectionString("Conn"),
//    ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("Conn"))));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
