using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Todo.Application.Todos.Commands.CreateTodoList;
using Todo.Application.Todos.Commands.DeleteTodoList;
using Todo.Application.Todos.Commands.UpdateTodoList;
using Todo.Application.Todos.Queries.GetTodoList;
using Todo.Libraries.Models;

namespace Todo.API.Endpoints
{
    public static class TodoList
    {
        public static WebApplication MapTodoEndpoints(this WebApplication app)
        {
            app.MapPost(nameof(CreateTodoList), CreateTodoList);
            app.MapGet(nameof(GetTodos), GetTodos);
            app.MapPut(nameof(UpdateTodoList), UpdateTodoList);
            app.MapDelete("DeleteTodoList/{listId}", DeleteTodoList);
            return app;
        }

        [ProducesResponseType<TodoListDto>(201, Description = "When todo list is created successfully.")]
        [ProducesResponseType<ProblemDetails>(400, Description = "When failed to create new todo list.")]
        static async Task<Results<Created<TodoListDto>, BadRequest>> CreateTodoList(ISender sender, CreateTodoListCommand command)
        {
            var response = await sender.Send(command);
            return response is null ? TypedResults.BadRequest() : TypedResults.Created($"/{response.Id}", response);
        }

        [ProducesResponseType(200, Description = "Delete successfully.")]
        [ProducesResponseType<ProblemDetails>(400, Description = "If deletion process is failed.")]
        static async Task<Results<Ok, BadRequest>> DeleteTodoList(ISender sender, Guid ListId)
        {
            var response = await sender.Send(new DeleteTodoListCommand(ListId));
            return response ? TypedResults.Ok() : TypedResults.BadRequest();
        }

        [ProducesResponseType(200, Description = "If the list is updated successfully.")]
        [ProducesResponseType<ProblemDetails>(400, Description = "If list failed to update.")]
        static async Task<Results<Ok, BadRequest>> UpdateTodoList(ISender sender, UpdateTodoListCommand command)
        {
            var response = await sender.Send(command);
            return response ? TypedResults.Ok() : TypedResults.BadRequest();
        }

        [ProducesResponseType<List<TodoListDto>>(200, Description = "Get the Todo list model response.")]
        [ProducesResponseType<ProblemDetails>(404)]
        static async Task<Results<Ok<List<TodoListDto>>, NotFound>> GetTodos(ISender sender)
        {
            var response = await sender.Send(new GetTodoListQuery());
            return response is null ? TypedResults.NotFound() : TypedResults.Ok(response);
        }
    }
}
