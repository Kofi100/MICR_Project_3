using AutoMapper;
using BusinessLogic;
using Domain;
using WebUI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//builder.Services.AddControllersWithViews(option =>
//{
//    option.Filters.Add<AuthorizationFilter>();
//});

// Configure DbConnectionString from appsettings.json
builder.Services.Configure<DbConnectionString>(
    builder.Configuration.GetSection("ConnectionStrings")
);

// Configure AppSettings from appsettings.json
builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("AppSettings")
);

// Register custom authorization filter
builder.Services.AddScoped<AuthorizationFilter>();

// Register authorization helper
builder.Services.AddScoped<AuthorizationHelper>();

builder.Services.AddScoped<T24RestClient>();

// Configure AutoMapper with profiles from BusinessLogic assembly
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MicrProfileMapper>();
});

// Register business logic services
builder.Services.RegisterBusinessLogic();

// Register HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// Configure antiforgery options
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
});

// Configure session management
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(15);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    //app.UseHsts();
}

app.UseHttpsRedirection();
app.UseHsts(); // Enforce HTTP Strict Transport Security
app.UseStaticFiles();

app.UseRouting();
app.UseSession(); // Enable session management
app.UseAuthorization();

// Define default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();
