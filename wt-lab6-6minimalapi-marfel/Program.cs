using Microsoft.EntityFrameworkCore;
using wt_lab7_7postgres_efcore_marfel.Models;
using wt_lab7_7postgres_efcore_marfel.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Настройка подключения к базе данных
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Получаем строку подключения из переменной окружения Render (DATABASE_URL)
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
if (!string.IsNullOrWhiteSpace(databaseUrl))
{
    var uri = new Uri(databaseUrl);
    var userInfo = uri.UserInfo.Split(':', 2);
    // Формируем строку подключения для Npgsql из формата Render
    connectionString = $"Host={uri.Host};Port={uri.Port};Database={uri.AbsolutePath.TrimStart('/')};Username={Uri.UnescapeDataString(userInfo[0])};Password={Uri.UnescapeDataString(userInfo[1])};SSL Mode=Require;Trust Server Certificate=true";
}

// Регистрируем контекст базы данных
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

// Подключаем Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2. Автоматическое применение миграций при запуске
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate(); // Создает БД и применяет все миграции
}

// Настройка Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// === ЭНДПОИНТЫ ===
app.MapGet("/", () => Results.Content("<h1 style='font-family: sans-serif;'>Minimal API работает с PostgreSQL!</h1>", "text/html", System.Text.Encoding.UTF8));

app.MapGet("/api/info", () => new
{

    Application = "Web Technologies",
    Technology = "ASP.NET Core Minimal API + EF Core + PostgreSQL",
    Version = "2.0"
});

// 1. Получение списка всех задач (GET)
app.MapGet("/api/products", async (AppDbContext db) =>
{
    var tasks = await db.Tasks.ToListAsync();
    return Results.Ok(tasks);
});

// 2. Получение задачи по ID (GET)
app.MapGet("/api/products/{id}", async (int id, AppDbContext db) =>
{
    var task = await db.Tasks.FirstOrDefaultAsync(x => x.Id == id);
    if (task == null) return Results.NotFound();
    return Results.Ok(task);
});

// 3. Поиск по названию (GET)
app.MapGet("/api/products/search", async (string? search, AppDbContext db) =>
{
    var query = db.Tasks.AsQueryable();
    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(x => x.Title.ToLower().Contains(search.ToLower()));
    }
    var tasks = await query.ToListAsync();
    return Results.Ok(tasks);
});

// 4. Кастомный LINQ-запрос: Получить только невыполненные задачи (GET)
app.MapGet("/api/products/pending", async (AppDbContext db) =>
{
    var tasks = await db.Tasks
        .Where(x => !x.IsCompleted)
        .OrderBy(x => x.Priority)
        .ToListAsync();
    return Results.Ok(tasks);
});

// 5. Создание новой задачи (POST)
app.MapPost("/api/products", async (ProjectTask task, AppDbContext db) =>
{
    db.Tasks.Add(task);
    await db.SaveChangesAsync(); // Сохраняем в базу!
    return Results.Created($"/api/products/{task.Id}", task);
});

// 6. Обновление задачи (PUT)
app.MapPut("/api/products/{id}", async (int id, ProjectTask updatedTask, AppDbContext db) =>
{
    var task = await db.Tasks.FirstOrDefaultAsync(x => x.Id == id);
    if (task == null) return Results.NotFound();

    task.Title = updatedTask.Title;
    task.Assignee = updatedTask.Assignee;
    task.Priority = updatedTask.Priority;
    task.IsCompleted = updatedTask.IsCompleted;

    await db.SaveChangesAsync(); // Сохраняем изменения
    return Results.Ok(task);
});

// 7. Удаление задачи (DELETE)
app.MapDelete("/api/products/{id}", async (int id, AppDbContext db) =>
{
    var task = await db.Tasks.FirstOrDefaultAsync(x => x.Id == id);
    if (task == null) return Results.NotFound();

    db.Tasks.Remove(task);
    await db.SaveChangesAsync(); // Удаляем из базы
    return Results.NoContent();
});

// Настройка порта для Render
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");