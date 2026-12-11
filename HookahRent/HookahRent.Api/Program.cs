var builder = WebApplication.CreateBuilder(args); // подготавливает приложение и позволяет настроить его до запуска (настройка приложения)

// Add services to the container.

builder.Services.AddControllers(); // добавляем поддержку контроллеров в приложение
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(); // регистрируем генерацию документации OpenAPI, которая опишет доступные endpoints, методы запросов, параметры и ответы

var app = builder.Build(); // создается готовый объект приложения

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) // если в режиме разработки то рег endpoint док OpenAPI
{
    app.MapOpenApi();
}

app.UseHttpsRedirection(); // перенаправляет HTTP на HTTPS

app.UseAuthorization(); // подключение middleware авторизации (сможем определять какие юзеры делают какие действия)

app.MapControllers(); // подключение маршрутов контроллеров к приложению

app.Run(); // запуск приложения и начало приемки HTTP-запросы
