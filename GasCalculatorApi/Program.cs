using GasCalculatorApi.Data;
using GasCalculatorApi.Services;
using GasCalculatorApi.Components;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. База данных
builder.Services.AddDbContext<GasDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Сервисы для Blazor и API
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрация сервиса расчетов
builder.Services.AddScoped<CalculationService>();
// Настраиваем HttpClient для отправки запросов на локалхост
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7018/") });

var app = builder.Build();

// 3. Конфигурация конвейера (Middleware)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();   // Позволяет отдавать CSS, JS и картинки
app.UseAntiforgery();    // Защита форм (нужна для .NET 8 Blazor)

app.UseAuthorization();

// 4. Маршрутизация
app.MapControllers(); // Твои API эндпоинты

// Главная точка входа для Blazor интерфейса
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();