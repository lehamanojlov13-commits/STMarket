using STMarket.Server.Services;
using Microsoft.EntityFrameworkCore;
using STMarket.Server.Data;
var builder = WebApplication.CreateBuilder(args);

// Настройка порта для Render
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// Подключение контроллеров
builder.Services.AddControllers();
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

if (Uri.TryCreate(connectionString, UriKind.Absolute, out var databaseUri)
    && (databaseUri.Scheme == "postgres" || databaseUri.Scheme == "postgresql"))
{
    var userInfo = databaseUri.UserInfo.Split(':', 2);

    var npgsqlBuilder = new Npgsql.NpgsqlConnectionStringBuilder
    {
        Host = databaseUri.Host,
        Port = databaseUri.IsDefaultPort ? 5432 : databaseUri.Port,
        Database = databaseUri.AbsolutePath.TrimStart('/'),
        Username = Uri.UnescapeDataString(userInfo[0]),
        Password = userInfo.Length > 1
            ? Uri.UnescapeDataString(userInfo[1])
            : "",
        SslMode = Npgsql.SslMode.Require
    };

    connectionString = npgsqlBuilder.ConnectionString;
}

builder.Services.AddDbContext<MarketDbContext>(options =>
    options.UseNpgsql(connectionString));
builder.Services.AddScoped<PriceHistoryService>();
builder.Services.AddScoped<PriceBatchCollector>();
builder.Services.AddSingleton<AuctionRequestLock>();
builder.Services.AddHttpClient<ExboApiService>();
builder.Services.AddHttpClient<ItemCatalogService>();


builder.Services.AddOpenApi();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MarketDbContext>();
    db.Database.Migrate();
}

// OpenAPI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Проверка работоспособности сервера
app.MapGet("/", () => Results.Ok(new
{
    application = "STMarket",
    status = "running",
    message = "STMarket server is working"
}));

app.MapControllers();

app.Run();