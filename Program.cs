using LibrarySystem.Repositories;
using LibrarySystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавляем контроллеры
builder.Services.AddControllers();

// Добавляем Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Library API", Version = "v1" });
});

// CORS для веб-интерфейса
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Регистрация зависимостей
var basePath = Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.FullName 
    ?? AppContext.BaseDirectory;
var dataPath = Path.Combine(basePath, "Data", "books.json");

builder.Services.AddSingleton<IBookRepository>(
    new JsonBookRepository(dataPath));
builder.Services.AddScoped<IBookService, BookService>();

var app = builder.Build();

// Swagger (доступен всегда)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Library API V1");
    c.RoutePrefix = string.Empty; // Swagger на корне http://localhost:5083
});

// Middleware
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

Console.WriteLine("✅ API запущен!");
Console.WriteLine("📚 Swagger: http://localhost:5083");
Console.WriteLine("📖 Books API: http://localhost:5083/api/books");

app.Run();