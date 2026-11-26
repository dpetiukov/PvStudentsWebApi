using PvStudentsWebApi;
using System.Net;
using System.Text.Json;

var dbContext = new AppDbContext();
dbContext.Database.EnsureCreated();

// camelCase PascalCase snake_case kebab-case

var jsonOptions = new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};

// Об'єкт, який буде слухати запити по мережі до цього серверу
var server = new HttpListener();
server.Prefixes.Add("http://+:5000/students/");
server.Prefixes.Add("http://+:5000/cars/");
server.Prefixes.Add("http://+:5000/owners/");
server.Start();

// Бескінечний цикл обробки вхідних запитів
while (true)
{
    // Потік зависає на цьому моменті і чекає поки хтось зверенться до сервера
    // Все дані про зверення знаходяться в об'єкті httpContext
    var httpContext = server.GetContext();

    // response - об'єкт, через котрий формується відповідь сервера
    var response = httpContext.Response;

    response.Headers.Add("Content-Type", "application/json");
    response.StatusCode = 200;

    object? data = null;

    var path = httpContext.Request.Url?.AbsolutePath.ToLower();

    switch (path)
    {
        case "/students/":
            data = dbContext.Students.ToList();
            break;
        case "/cars/":
            data = dbContext.Cars.ToList();
            break;
        case "/owners/":
            data = dbContext.Owners.ToList();
            break;
    }

    using var outputStream = new StreamWriter(response.OutputStream);
    outputStream.WriteLine(JsonSerializer.Serialize(data, jsonOptions));
    outputStream.Flush();
}