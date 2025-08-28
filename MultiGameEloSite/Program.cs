using MultiGameEloSite.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddMemoryCache();

builder.Services.AddHttpClient("Faceit", (sp, client) =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    var apiKey = cfg["Faceit:ApiKey"] ?? "";
    client.BaseAddress = new Uri("https://open.faceit.com/data/v4/");
    if (!string.IsNullOrWhiteSpace(apiKey))
        client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
});

builder.Services.AddHttpClient();

builder.Services.Configure<ApiEndpointsOptions>(builder.Configuration.GetSection("ExternalApis"));
builder.Services.Configure<CacheOptions>(o =>
{
    o.CacheSeconds = builder.Configuration.GetValue<int?>("CacheSeconds") ?? 60;
});

builder.Services.AddSingleton<IGameLeaderboardService, GameLeaderboardService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();
