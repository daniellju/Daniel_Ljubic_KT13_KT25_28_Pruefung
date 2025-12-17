using Blazer_Prüfung.Components;
using Blazer_Prüfung.Models;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// register DbContext so components can inject it
builder.Services.AddScoped<MyDbContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Seed sample data if missing so that Klasse/Lehrer/Schulzimmer selections work
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MyDbContext>();

    // ensure database exists (OnConfiguring in MyDbContext will use the connection string)
    try
    {
        if (!db.Klasses.Any())
        {
            db.Klasses.AddRange(
                new Klasse { Bezeichnung = "INF22" },
                new Klasse { Bezeichnung = "INF23" }
            );
        }

        if (!db.Lehrers.Any())
        {
            db.Lehrers.AddRange(
                new Lehrer { Vorname = "Anna", Nachname = "Muster" },
                new Lehrer { Vorname = "Peter", Nachname = "Lehrer" }
            );
        }

        if (!db.Schulzimmers.Any())
        {
            db.Schulzimmers.AddRange(
                new Schulzimmer { Bezeichnung = "A101" },
                new Schulzimmer { Bezeichnung = "B202" }
            );
        }

        db.SaveChanges();
    }
    catch
    {
        // ignore seeding errors during startup (e.g., DB not reachable)
    }
}

app.Run();
