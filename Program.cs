using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineSMS.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<OnlineSmsContext>(Options =>
Options.UseSqlServer(builder.Configuration.GetConnectionString("dbcs")));

builder.Services.AddHttpContextAccessor();


//session
//app.UseRouting();
builder.Services.AddSession();
var app = builder.Build();
app.UseSession();
//app.UseAuthorization();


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
