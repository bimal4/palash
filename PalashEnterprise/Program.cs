using Microsoft.Data.SqlClient;
using PalashEnterprise.Application.Interfaces.Repositories.User;
using PalashEnterprise.Application.Interfaces.Services.User;
using PalashEnterprise.Application.Services.User;
using PalashEnterprise.Persistence.Dapper;
using PalashEnterprise.Persistence.Repositories;
using System.Data;
using PalashEnterprise.Persistence.Context;
using PalashEnterprise.Persistence.Dapper;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();
builder.Services.AddScoped<DbContext>();

builder.Services.AddScoped<IDapperHelper, DapperHelper>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

//builder.Services.AddScoped<IDbConnection>(x =>
//    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));
// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

//app.MapStaticAssets();
app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
