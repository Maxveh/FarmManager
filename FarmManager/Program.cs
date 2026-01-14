using FarmManager.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using FarmManager.Utility;
using Microsoft.AspNetCore.Identity.UI.Services;
using FarmManager.Services;
using FarmManager.Models;
using FarmManager.Areas.FarmWorker.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));



builder.Services.AddRazorPages();
builder.Services.AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = $"/Identity/Account/Login";
    options.LogoutPath = $"/Identity/Account/Logout";
    options.AccessDeniedPath = $"/Identity/Account/AccessDenied";
});


//builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<SandboxPaymentGateway>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddHostedService<FeedAlertBackgroundService>();
builder.Services.AddScoped<IFeedAlertService, FeedAlertService>();
builder.Services.AddScoped<IBookingService, BookingServic>();
builder.Services.AddScoped<IStockItemService, StockItemService>();
builder.Services.AddScoped<IShoppingCartService, ShoppingCartService>();
builder.Services.AddTransient<ICertificateGenerator, CertificateGenerator>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<SearchService>();
builder.Services.AddScoped<QRCodeGenerator>();
builder.Services.AddScoped<SandboxPaymentGateway>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<ContractService>();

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
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{area=FarmManager}/{controller=Home}/{action=Index}/{id?}");


app.Run();
