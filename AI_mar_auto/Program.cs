using AI_mar_auto.Data;
using AI_mar_auto.Models;
using AI_mar_auto.Services;
using Google.Cloud.AIPlatform.V1;
using Hangfire;
using Hangfire.Dashboard;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using SendGrid;
// using SendGrid.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Database configuration
var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection") ??
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Use the same connection for Hangfire to avoid separate database requirement
var hangfireConnection = defaultConnection;

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(defaultConnection));

// Identity configuration
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

// Hangfire configuration
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(hangfireConnection, new SqlServerStorageOptions
    {
        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
        QueuePollInterval = TimeSpan.Zero,
        UseRecommendedIsolationLevel = true,
        DisableGlobalLocks = true
    }));

builder.Services.AddHangfireServer(options =>
{
    options.WorkerCount = builder.Configuration.GetValue<int>("Hangfire:WorkerCount");
    options.Queues = builder.Configuration.GetSection("Hangfire:Queues").Get<string[]>() ?? new[] { "default" };
});

// SendGrid configuration
var sendGridApiKey = builder.Configuration["SendGrid:ApiKey"];
if (!string.IsNullOrEmpty(sendGridApiKey))
{
    builder.Services.AddTransient<ISendGridClient>(provider =>
        new SendGridClient(sendGridApiKey));
}
else
{
    // Add a dummy SendGrid client for development
    builder.Services.AddTransient<ISendGridClient>(provider =>
        new SendGridClient("dummy-key"));
}

// HTTP Client for Gemini AI Service
builder.Services.AddHttpClient<IGeminiAIService, GeminiAIService>();

// Register custom services
// Use GmailSmtpService for real email sending
builder.Services.AddScoped<IEmailService, GmailSmtpService>();

// Alternative options:
// builder.Services.AddScoped<IEmailService, SimpleEmailService>(); // For testing (logs only)
// builder.Services.AddScoped<IEmailService, EmailService>(); // For SendGrid
builder.Services.AddScoped<IGeminiAIService, GeminiAIService>(); // Now using HTTP client with API key
builder.Services.AddScoped<ICsvImportService, CsvImportService>();

// Configure file upload settings
builder.Services.Configure<IWebHostEnvironment>(env =>
{
    var uploadsPath = Path.Combine(env.WebRootPath, "uploads");
    var tempPath = Path.Combine(env.WebRootPath, "temp");
    
    Directory.CreateDirectory(uploadsPath);
    Directory.CreateDirectory(tempPath);
});

// Add MVC services
builder.Services.AddControllersWithViews();

// Add API controllers if needed
builder.Services.AddControllers();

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

// Add Identity middleware
app.UseAuthentication();
app.UseAuthorization();

// Configure Hangfire Dashboard
var hangfireDashboardPath = builder.Configuration["Hangfire:DashboardPath"] ?? "/hangfire";
app.UseHangfireDashboard(hangfireDashboardPath, new DashboardOptions
{
    Authorization = new[] { new HangfireAuthorizationFilter() }
});

// Configure routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Add Identity routes
app.MapRazorPages();

// Add API routes if needed
app.MapControllers();

// Database initialization and seeding
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    
    try
    {
        // Ensure database is created
        if (app.Environment.IsDevelopment())
        {
            await context.Database.EnsureCreatedAsync();
            
            // Seed sample data
            await AI_mar_auto.Data.SeedData.InitializeAsync(services);
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred seeding the database.");
    }
}

app.Run();

// Hangfire authorization filter for dashboard access
public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        
        // In development, allow all access
        if (httpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment())
        {
            return true;
        }
        
        // In production, require authentication
        return httpContext.User.Identity?.IsAuthenticated == true;
    }
}
