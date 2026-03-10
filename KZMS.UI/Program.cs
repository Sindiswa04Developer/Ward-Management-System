using KZMS.Adminstrator.Repository;
using KZMS.Auth.Repository;
using KZMS.DataAccess.SqlDatabaseAccess;
using KZMS.Doctor.Repository;
using KZMS.Nurse.Repository;
using KZMS.SisterNurse.Repository;
using KZMS.SCRIPTMANAGER.Repository;
using KZMS.STOCKMANAGER.Repository;
using KZMS.UI.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Session;
using KZMS.WardAdmin.WardAdminRepository;
using Rotativa.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(option => option.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ISqlDataAccess, SqlDataAccess>();
builder.Services.AddTransient<IAuthRepository, AuthRepository>();
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IUserInfoService, UserInfoService>();
builder.Services.AddTransient<IDoctorRepository, DoctorRepository>();
builder.Services.AddTransient<INurseRepository, NurseRepository>();
builder.Services.AddTransient<ISisterNurseRepository, SisterNurseRepository>();
builder.Services.AddTransient<IScriptManagerRepository, ScriptManagerRepository>();
builder.Services.AddTransient<IStockManagerRepository, StockManagerRepository>();
builder.Services.AddTransient<IWardAdminRepository, WardAdminRepository>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(x =>
    {
        x.LoginPath = "/Account/AccessDenied";
    });

// Add session support
builder.Services.AddDistributedMemoryCache(); // Required for session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Set session timeout
    options.Cookie.HttpOnly = true; // Optional
    options.Cookie.IsEssential = true; // Ensure cookie is set for non-essential cookies
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // Add this line to enable session
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
RotativaConfiguration.Setup(app.Environment.WebRootPath, "Rotativa");
app.Run();
