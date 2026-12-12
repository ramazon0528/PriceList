using System.Text.Json.Serialization;
using Application.Services;
using Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddControllers();
builder.Services.AddInfrastructure(connectionString!);

builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ProductService>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet(
    "/test",
    () =>
    {
        return Results.Ok();
    }
);

app.MapControllers();

app.Run();

//           ||                         ||
//      |......................................................
//                          ||                          ||


// 100 - информационные
// 200 - успешные
// 200 - Ок
// 201 - Created - успешное создание нового ресурса
// 204 - NoContent -
// 300 - перенаправление
// 400 - ошибка клиента
// 400 - BadRequest - Неправильный запрос
// 401 - Unauthorized - Клиент не аутентифицирован
// 403 - Forbidden - У клиента нет прав доступа
// 404 - NotFound - несуществующий ресурс
// 409 -
// 415 -
// 500 - ошибка сервера
