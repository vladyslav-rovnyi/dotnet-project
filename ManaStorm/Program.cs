using ManaStorm.Components;
using ManaStorm.Data;
using ManaStorm.Services;
using Microsoft.EntityFrameworkCore;
using ManaStorm.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ILocalStorageService = ManaStorm.Services.ILocalStorageService;

var builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseNpgsql(connectionString)
);


builder.Services.AddMemoryCache();
builder.Services.AddSingleton<CardCacheService>();
builder.Services.AddScoped<ICardService, CardService>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped<ILocalStorageService, LocalStorageService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

builder.Services.AddScoped<ShoppingCartService>();
builder.Services.AddScoped<IShoppingCartService>(sp => sp.GetRequiredService<ShoppingCartService>());

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/login";
    });

builder.Services.AddHttpContextAccessor();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var cardCacheService = scope.ServiceProvider.GetRequiredService<CardCacheService>();
    await cardCacheService.GetAllCardsAsync();
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

using (var scope = app.Services.CreateScope()){
    var services = scope.ServiceProvider;
    try
    {
        var dbContext = services.GetRequiredService<MyDbContext>();
        Console.WriteLine("Testing database connection...");
        
        bool canConnect = dbContext.Database.CanConnect();
        Console.WriteLine($"Connection to database: {(canConnect ? "Successful" : "Failed")}");

        if (canConnect)
        {
            var formats = dbContext.Formats.ToList();
            Console.WriteLine($"Retrieved {formats.Count} formats from database:");
            foreach (var format in formats)
            {
                Console.WriteLine($"- ID: {format.Id}, Name: {format.Name}");
            }
            
            int cardCount = dbContext.Set<ManaStorm.Models.Card>().Count();
            Console.WriteLine($"Total cards in database: {cardCount}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database test failed with error: {ex.Message}");
    }
}

app.Run();
