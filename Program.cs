using Microsoft.EntityFrameworkCore;
using PlantInfo.Data;
using PlantInfo.Services;
using Microsoft.AspNetCore.StaticFiles;

using GrapeCity.ActiveReports;
using GrapeCity.ActiveReports.Web.Viewer;
using GrapeCity.ActiveReports.Web.Viewer.Services;
using GrapeCity.ActiveReports.PageReportModel;


// Thêm using cho Identity và Authorization
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using PlantInfo.Models; // Chứa class PinfoUser kế thừa IdentityUser
using Microsoft.Extensions.DependencyInjection;
using PlantInfo.Repositories;
using Microsoft.AspNetCore.Identity.UI.Services;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký DbContext với chuỗi kết nối lấy từ appsettings.json
builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PlantInfoDb")));

// Đăng ký repository 
builder.Services.AddScoped<IPlantRepository, PlantRepository>();
builder.Services.AddScoped<IReportRepository, ReportRepository>();
// Đăng ký service nghiệp vụ
builder.Services.AddScoped<IPlantService, PlantService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IPinfoPlantRepository, PinfoPlantRepository>();
builder.Services.AddScoped<ICareService, CareService>();
builder.Services.AddScoped<IPinfoCategoryRepository, PinfoCategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IPinfoDiseaseRepository, PinfoDiseaseRepository>();
builder.Services.AddScoped<IDiseaseService, DiseaseService>();
builder.Services.AddScoped<IPinfoTagRepository, PinfoTagRepository>();
builder.Services.AddScoped<ITagService, TagService>();
builder.Services.AddScoped<IPinfoTaxonomyRepository, PinfoTaxonomyRepository>();
builder.Services.AddScoped<ITaxonomyService, TaxonomyService>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IFavoriteRepository, FavoriteRepository>();
builder.Services.AddScoped<IFavoriteService, FavoriteService>();
builder.Services.AddScoped<IPlantImageRepository, PlantImageRepository>();
builder.Services.AddScoped<IPlantImageService, PlantImageService>();

builder.Services.AddScoped<IDashboardSummaryRepository, DashboardSummaryRepository>();
builder.Services.AddScoped<IDashboardSummaryService, DashboardSummaryService>();

builder.Services.AddScoped<ISearchHistoryRepository, SearchHistoryRepository>();
builder.Services.AddScoped<ISearchHistoryService, SearchHistoryService>();

builder.Services.AddScoped<ICommentRepository, CommentRepository>();
builder.Services.AddScoped<ICommentService, CommentService>();

builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();

builder.Services.AddTransient<GeminiPlantInfoService>();

builder.Services.AddTransient<GeminiAnalysisService>();
// Đăng ký HttpClientFactory
builder.Services.AddHttpClient();

// Đăng ký AI Service của bạn
builder.Services.AddScoped<IAiCareService, GeminiAiCareService>();
builder.Services.AddScoped<IPlantIdentifierService, GeminiPlantIdentifierService>(); 

// Cấu hình ASP.NET Core Identity
builder.Services.AddIdentity<PinfoUser, IdentityRole<int>>(options =>
{
    // Chính sách mật khẩu
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;

    // Cấu hình lockout
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // Yêu cầu xác nhận email trước khi đăng nhập 
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<MyDbContext>()
.AddDefaultTokenProviders();

// Cấu hình Cookie Authentication
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
    options.LoginPath = "/Authentication/Login";
    options.AccessDeniedPath = "/Authentication/AccessDenied";
    options.LogoutPath = "/Authentication/Logout";
});

// Cấu hình session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Razor Pages + phân quyền
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
    options.Conventions.AllowAnonymousToPage("/Authentication/Login");
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("super_admin", "content_admin", "report_admin"));
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});


var app = builder.Build();

// Kiểm tra kết nối DB
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MyDbContext>();
    try
    {
        if (dbContext.Database.CanConnect())
            Console.WriteLine("Kết nối database thành công!");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Kết nối database thất bại: " + ex.Message);
    }
}

// ===== Seed role và user admin =====
async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
{
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<PinfoUser>>();

    var roles = new[] { "super_admin", "content_admin", "report_admin", "enduser" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole<int>(role));
        }
    }

    var adminUser = await userManager.FindByNameAsync("admin");
    if (adminUser == null)
    {
        adminUser = new PinfoUser
        {
            UserName = "admin",
            Email = "admin@example.com",
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow,
            Role = "super_admin"
        };

        var createResult = await userManager.CreateAsync(adminUser, "Admin@123");
        if (createResult.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "super_admin");
            Console.WriteLine("Tạo user admin thành công!");
        }
        else
        {
            Console.WriteLine("Tạo user admin thất bại: " + string.Join(", ", createResult.Errors.Select(e => e.Description)));
        }
    }
}

var provider = new FileExtensionContentTypeProvider();
provider.Mappings[".rdlx-json"] = "application/json";

app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = provider
});

using (var scope = app.Services.CreateScope())
{
    await SeedRolesAndAdminAsync(scope.ServiceProvider);
}

// Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// app.MapRazorPages();

app.UseSession();

// Bắt buộc: Authentication phải trước Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
