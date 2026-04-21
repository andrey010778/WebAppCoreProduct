using Microsoft.Extensions.Logging.Abstractions;
using System.Security.Cryptography.X509Certificates;

namespace WebAppMinimalAPI00
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }




            var todos = new List<Todo>
            {
                new Todo(1, "Study Minimal API"),
                new Todo(2, "Write first code")
            };

            app.MapGet("/todos", () => todos);

            app.MapGet("/todos/{id}", (int id) =>
                todos.Find(t => t.Id == id) is Todo todo ? Results.Ok(todo) :
                Results.NotFound());

            app.MapPost("/todos", (Todo todo) =>
            {
                todos.Add(todo);
                return Results.Created($"/todos/{todo.Id}", todo);
            });

            app.MapDelete("/todos/{id}", (int id) =>
            {
                var todo = todos.Find(t => t.Id == id);
                if (todo is null) return Results.NotFound();
                todos.Remove(todo);
                return Results.NoContent();
            });



            app.Run();
        }

            public record Todo(int Id, string Title, bool IsCompleted = false);
    }
}


