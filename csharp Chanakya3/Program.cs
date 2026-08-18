using Blazorise;
using Blazorise.Bootstrap;
using Blazorise.Icons.FontAwesome;
using Blazorise.RichTextEdit;
using Chanakya3;
using Chanakya3.Data;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using PdfSharp.Fonts;
using Chanakya3.Controllers;

var builder = WebApplication.CreateBuilder(args);

OfficeOpenXml.ExcelPackage.License.SetNonCommercialPersonal("NSBBPO");

// Add services to the container
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddHttpContextAccessor();

builder.Services
    .AddBlazorise(options =>
    {
        options.Immediate = true;
    })
    .AddBootstrapProviders()
    .AddFontAwesomeIcons()
    .AddBlazoriseRichTextEdit();

builder.Services.AddBlazoriseRichTextEdit();

builder.Services.AddDbContext<DbCntx>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("NSB9")));
builder.Services.AddDbContext<DbCntxB>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("NSB9")));


builder.Services.AddScoped(sp =>
{
    var nav = sp.GetRequiredService<NavigationManager>();
    return new HttpClient { BaseAddress = new Uri(nav.BaseUri) };
});

builder.Services.AddControllers();

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 20 * 1024 * 1024; // 20 MB
});

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 20 * 1024 * 1024; // 20 MB
});

builder.Services.AddDbContext<DbCntxAss>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("NSB9")));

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

//app.UseAntiforgery();
//app.MapRazorComponents<App>()
//    .AddInteractiveServerRenderMode();

app.MapBlazorHub();
app.MapRazorPages();
app.MapFallbackToPage("/_Host");
app.MapControllers();

app.Run();