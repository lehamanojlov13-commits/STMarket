using STMarket.Server.Services;
var builder = WebApplication.CreateBuilder(args);

// Настройка порта для Render
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// Подключение контроллеров
builder.Services.AddControllers();
builder.Services.AddHttpClient<ExboApiService>();
builder.Services.AddHttpClient<ItemCatalogService>();
builder.Services.AddOpenApi();

var app = builder.Build();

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
