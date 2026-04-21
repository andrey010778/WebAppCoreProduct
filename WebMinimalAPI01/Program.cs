using Microsoft.AspNetCore.Mvc.ApplicationParts;
using System.Security.Cryptography.X509Certificates;

namespace WebMinimalAPI01
{
    public class Program
    {

        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddSingleton<TodoRepository>();
            var app = builder.Build();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }


            app.MapGet("/todos/{id}", (int id, TodoRepository repo) =>
            {
                var item = repo.GetById(id);

                return item is not null ? Results.Ok(item) : Results.NotFound();
            });
            app.MapDelete("/todos/{id}", (int id, TodoRepository repo) =>
            {
                var deleted = repo.Delete(id);

                return deleted ? Results.NoContent() : Results.NotFound();
            });

            app.MapGet("/todos", (TodoRepository repo) => repo.GetAll());

            app.MapPost("/todos", (Todo item, TodoRepository repo) =>
            {
                var createdItem = repo.Add(item);
                return Results.Created($"/todos/{createdItem.Id}", createdItem);
            });

            app.MapPut("/todos/{id}", (int id, Todo inputItem, TodoRepository repo) =>
            {
                var sucess = repo.Update(id, inputItem);
                return sucess ? Results.NoContent() : Results.NotFound();
            });





            app.Run();
        }

        public class Todo
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public bool IsCompleted { get; set; } = false;
        }


        public class TodoRepository
        {
            private readonly List<Todo> _todos = new();
            private int _nextId = 1;

            public List<Todo> GetAll() => _todos;

            public Todo Add(Todo item)
            {
                item.Id = _nextId++;
                _todos.Add(item);
                return item;

            }
            //public void Add(Todo item) => _todos.Add(item);

            public Todo? GetById(int id)
            {
                return _todos.FirstOrDefault(t => t.Id == id);
            }

            public bool Delete(int id)
            {
                var item = GetById(id);
                if (item is null) return false;

                _todos.Remove(item);
                return true;
            }

            public bool Update(int id, Todo updatedItem)
            {
                var existingItem = GetById(id);
                if (existingItem is null) return false;

                existingItem.Title = updatedItem.Title;
                existingItem.IsCompleted = updatedItem.IsCompleted;

                return true;
            }


            
        }
    }
}

