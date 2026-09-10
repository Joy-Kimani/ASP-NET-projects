using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);

// register the todo service for dependency injection.
// singleton for the one instance created
builder.Services.AddSingleton<ITodoService, TodoService>();

var app = builder.Build();

// app.MapGet("/", () => "Hello World!");

//logger middleware
app.Use(async (context, next) =>
{
    Console.WriteLine($"{DateTime.UtcNow}: {context.Request.Method} {context.Request.Path} Started.");
    await next(context);
    Console.WriteLine($"{DateTime.UtcNow}: {context.Request.Method} {context.Request.Path} Finished.");
});

// get all todos
app.MapGet("/todos", (ITodoService service) =>
{
    return TypedResults.Ok(service.GetAll());
});

//get by ID
app.MapGet("/todos/{id}", Results<Ok<Todo>, NotFound> (int id, ITodoService service) =>
{
    var todo = service.GetById(id);

    return todo is null
        ? TypedResults.NotFound() : TypedResults.Ok(todo);
});

//create a todo
app.MapPost("/todos", (Todo newTodo, ITodoService service) =>
{
    service.Add(newTodo);

    return TypedResults.Created($"/todos/{newTodo.Id}", newTodo);
})
.AddEndpointFilter<TodoValidationFilter>(); //endpoint filter

//update
app.MapPut("/todos/{id}", Results<Ok<Todo>, NotFound> (int id, Todo updatedTodo, ITodoService service) =>
{
    var updated = service.Update(id, updatedTodo);

    return updated is null
        ? TypedResults.NotFound() : TypedResults.Ok(updated);
})
.AddEndpointFilter<TodoValidationFilter>(); //endpoint filter

//delete
app.MapDelete("/todos/{id}", Results<NoContent, NotFound> (int id, ITodoService service) =>
{
    var deleted = service.Delete(id);

    return deleted
        ? TypedResults.NoContent() : TypedResults.NotFound();
});

app.Run();

class Todo
{
    public int Id { get; set; }

    public string Name { get; set; }

    public bool IsCompleted { get; set; }

    public Todo(int id, string name, bool isCompleted)
    {
        Id = id;
        Name = name;
        IsCompleted = isCompleted;
    }
}

// dependency injection
interface ITodoService
{
    List<Todo> GetAll();
    Todo? GetById(int id);
    Todo Add(Todo todo);
    Todo? Update(int id, Todo updated);
    bool Delete(int id);
}
class TodoService : ITodoService
{
    private readonly List<Todo> _todos = new()
    {
        new Todo(1, "Chores", false),
        new Todo(2, "walk the dog", false),
        new Todo(3, "go for a run", false)
    };

    public List<Todo> GetAll() => _todos;

    public Todo? GetById(int id) => _todos.FirstOrDefault(t => t.Id == id);

    public Todo Add(Todo todo)
    {
        _todos.Add(todo);
        return todo;
    }

    public Todo? Update(int id, Todo updated)
    {
        var todo = GetById(id);
        if (todo is null) return null;

        todo.Name = updated.Name;
        todo.IsCompleted = updated.IsCompleted;
        return todo;
    }

    public bool Delete(int id)
    {
        var todo = GetById(id);
        if (todo is null) return false;

        _todos.Remove(todo);
        return true;
    }
}

// endpoint filters
class TodoValidationFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var todo = context.GetArgument<Todo>(0);

        if (string.IsNullOrWhiteSpace(todo.Name))
        {
            return Results.BadRequest("Todo name cannot be empty.");
        }

        return await next(context);
    }
}