using Blazorise;
using Blazorise.Bootstrap;
using Blazorise.Icons.FontAwesome;
using Blazorise.RichTextEdit;
using Chanakya3;
using Chanakya3.Controllers;
using Chanakya3.Data;
using Chanakya3.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using PdfSharp.Fonts;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

OfficeOpenXml.ExcelPackage.License.SetNonCommercialPersonal("NSBBPO");

// Add services to the container
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<BillApprovalService>();
builder.Services
    .AddBlazorise(options =>
    {
        options.Immediate = true;
    })
    .AddBootstrapProviders()
    .AddFontAwesomeIcons()
    .AddBlazoriseRichTextEdit();

// Register DbContexts and factories.
// Ensure DbContextOptions lifetime is compatible with the singleton factory by
// setting optionsLifetime to ServiceLifetime.Singleton.
builder.Services.AddDbContext<DbCntx>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("NSB9")),
    contextLifetime: ServiceLifetime.Scoped,
    optionsLifetime: ServiceLifetime.Singleton);

builder.Services.AddDbContextFactory<DbCntx>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("NSB9")));

builder.Services.AddDbContext<DbCntxB>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("NSB9")),
    contextLifetime: ServiceLifetime.Scoped,
    optionsLifetime: ServiceLifetime.Singleton);
builder.Services.AddDbContextFactory<DbCntxB>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("NSB9")));

// Register client DB context (scoped) — update connection string name to your actual key
builder.Services.AddDbContext<DBCntxClient>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("NSB9")),
    contextLifetime: ServiceLifetime.Scoped,
    optionsLifetime: ServiceLifetime.Singleton);

builder.Services.AddDbContextFactory<DBCntxClient>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("NSB9")));

builder.Services.AddControllers();


builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 20 * 1024 * 1024; // 20 MB
});

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 20 * 1024 * 1024; // 20 MB
});

// Add factory for Ass DB context
builder.Services.AddDbContext<DbCntxAss>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("NSB9")),
    contextLifetime: ServiceLifetime.Scoped,
    optionsLifetime: ServiceLifetime.Singleton);
builder.Services.AddDbContextFactory<DbCntxAss>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("NSB9")));

builder.Services.AddScoped(sp =>
{
    // NavigationManager ka use karke base address automatic mil jata hai
    var navigationManager = sp.GetRequiredService<NavigationManager>();
    return new HttpClient
    {
        BaseAddress = new Uri(navigationManager.BaseUri)
    };
});



builder.WebHost.ConfigureKestrel(options =>
{
    options.AllowSynchronousIO = true;
});


// Register PDFSharp font resolver
GlobalFontSettings.FontResolver = new CustomFontResolver();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapRazorPages();
app.MapFallbackToPage("/_Host");
app.MapControllers();

string physicalPath = "\\\\192.168.23.20\\Chanakya3";

app.MapGet("/visitimage", (string path) =>
{
    if (!System.IO.File.Exists(path))
        return Results.NotFound();

    var ext = Path.GetExtension(path).ToLower();

    var contentType = ext switch
    {
        ".jpg" => "image/jpeg",
        ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        _ => "application/octet-stream"
    };

    return Results.File(path, contentType);
});

// The "Virtual Directory" emulation - only register if the path exists and is accessible
if (Directory.Exists(physicalPath))
{
    try
    {
        var provider = new PhysicalFileProvider(physicalPath);
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = provider,
            RequestPath = "/ChanakyaDoc"
        });
        app.Logger.LogInformation("Registered static files from '{Path}' at request path '/ChanakyaDoc'.", physicalPath);
    }
    catch (System.Exception ex)
    {
        app.Logger.LogWarning(ex, "Failed to register static files from '{Path}'. Skipping registration.", physicalPath);
    }
}
else
{
    app.Logger.LogWarning("Static files directory '{Path}' not found. Skipping registration.", physicalPath);
}

app.Run();