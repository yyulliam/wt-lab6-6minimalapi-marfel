using wt_lab6_6minimalapi_marfel.Models;
using wt_lab6_6minimalapi_marfel.Data;

var builder = WebApplication.CreateBuilder(args);

// Подключаем Swagger для тестирования
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Настройка Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// === БЛОК 1: Базовые эндпоинты ===
app.MapGet("/", () => Results.Content("<h1 style='font-family: sans-serif;'>Minimal API работает!</h1>", "text/html", System.Text.Encoding.UTF8));
app.MapGet("/api/info", () =>
{
    return new
    {
        Application = "Web Technologies",
        Technology = "ASP.NET Core Minimal API",
        Version = "1.1"
    };
});

// === БЛОК 3: GET-запросы ===
// Получение списка всех задач (с фильтрацией по поиску)
app.MapGet("/api/products", (string? search) =>
{
    var tasks = ProjectTaskStore.Tasks.AsEnumerable();

    if (!string.IsNullOrWhiteSpace(search))
    {
        tasks = tasks.Where(x => x.Title.Contains(search, StringComparison.OrdinalIgnoreCase));
    }
    return Results.Ok(tasks);
});

// Получение задачи по ID
app.MapGet("/api/products/{id}", (int id) =>
{
    var task = ProjectTaskStore.Tasks.FirstOrDefault(x => x.Id == id);
    if (task == null)
        return Results.NotFound(); // 404

    return Results.Ok(task);
});

// === БЛОК 4: POST-запрос ===
app.MapPost("/api/products", (ProjectTask task) =>
{
    // Автогенерация ID
    task.Id = ProjectTaskStore.Tasks.Count == 0 ? 1 : ProjectTaskStore.Tasks.Max(x => x.Id) + 1;
    ProjectTaskStore.Tasks.Add(task);

    // Возвращаем 201 Created
    return Results.Created($"/api/products/{task.Id}", task);
});

// === БЛОК 5: PUT и DELETE ===
app.MapPut("/api/products/{id}", (int id, ProjectTask updatedTask) =>
{
    var task = ProjectTaskStore.Tasks.FirstOrDefault(x => x.Id == id);
    if (task == null)
        return Results.NotFound();

    task.Title = updatedTask.Title;
    task.Assignee = updatedTask.Assignee;
    task.Priority = updatedTask.Priority;
    task.IsCompleted = updatedTask.IsCompleted;

    return Results.Ok(task);
});

app.MapDelete("/api/products/{id}", (int id) =>
{
    var task = ProjectTaskStore.Tasks.FirstOrDefault(x => x.Id == id);
    if (task == null)
        return Results.NotFound();

    ProjectTaskStore.Tasks.Remove(task);
    return Results.NoContent(); // 204 No Content
});

app.Run();