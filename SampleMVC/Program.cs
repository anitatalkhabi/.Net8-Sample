using Microsoft.EntityFrameworkCore;
using SampleMVC.BLL;
using SampleMVC.DAL;
using DinkToPdf;
using DinkToPdf.Contracts;
using System;
using System.IO;
using System.Runtime.InteropServices;
using Rotativa.AspNetCore;

var builder = WebApplication.CreateBuilder(args);




// Register services
builder.Services
    .AddControllersWithViews()
    .AddNewtonsoftJson(options => options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver());

builder.Services.AddKendo();
builder.Services.AddHttpClient();
builder.Services.AddDbContext<BookStoreContext>(c =>
    c.UseSqlServer("Server=*; Initial Catalog=SampleTest; User Id=*; Password=*;TrustServerCertificate=Yes; Connection Timeout=0 "));

builder.Services.AddScoped<IBookService, BookService>();
 


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.UseRotativa();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
