using BlazorERP.Components;
using BlazorERP.Data;
using BlazorERP.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register ADO.NET DbHelper
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost;Database=BlazorERP;Trusted_Connection=true;TrustServerCertificate=true;";
builder.Services.AddSingleton(new DbHelper(connectionString));

// Register services
builder.Services.AddSingleton<TableService>();
builder.Services.AddSingleton<CrudService>();
builder.Services.AddSingleton<AuthService>();
builder.Services.AddSingleton<MenuService>();
builder.Services.AddSingleton<PermissionService>();

// Session service is scoped per circuit
builder.Services.AddScoped<SessionService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
