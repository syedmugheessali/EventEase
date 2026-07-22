using EventEase.Data;
using EventEase.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor(options => options.DetailedErrors = builder.Environment.IsDevelopment());
var connectionString = Environment.GetEnvironmentVariable("EVENTEASE_CONNECTION_STRING") ?? "Data Source=Data/eventease.db";
Directory.CreateDirectory(Path.Combine(builder.Environment.ContentRootPath, "Data"));
builder.Services.AddDbContextFactory<EventEaseDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<EventSessionState>();
builder.Services.AddScoped<EventService>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<EventEaseDbContext>>();
    await using var context = await factory.CreateDbContextAsync();
    await context.Database.EnsureCreatedAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
