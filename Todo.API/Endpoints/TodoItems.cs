using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Todo.Application.TodoItems.Commands.CreateTodoItem;
using Todo.Application.TodoItems.Commands.DeleteTodoItem;
using Todo.Application.TodoItems.Commands.UpdateTodoItem;
using Todo.Application.TodoItems.Queries.GetTodoItemById;
using Todo.Application.TodoItems.Queries.GetTodoItems;
using Todo.Libraries.Models;

namespace Todo.API.Endpoints
{
    public static class TodoItems
    {
        public static WebApplication MapTodoItemEndpoints(this WebApplication app)
        {
            app.MapPost("CreateTodoItem", CreateTodoItem);
            app.MapGet("GetTodoItems", GetTodoItems);
            app.MapGet("GetTodoItemsById/{itemId}", GetTodoItemsById);
            app.MapPut("UpdateTodoItem", UpdateTodoItem);
            app.MapDelete("DeleteItem/{id}", DeleteItem);

            return app;
        }

        [ProducesResponseType<TodoItemDto>(200, Description = "Get the todo item by id", Type = typeof(TodoItemDto))]
        [ProducesResponseType<ProblemDetails>(404, Description = "Todo items not found.")]
        static async Task<Results<Ok<TodoItemDto>, NotFound>> GetTodoItemsById(ISender sender, Guid itemId)
        {
            var response = await sender.Send(new GetTodoItemByIdQuery(itemId));
            return response is null ? TypedResults.NotFound() : TypedResults.Ok(response);
        }

        [ProducesResponseType<List<TodoItemDto>>(200, Description = "Get list all todo items from the todo list.")]
        [ProducesResponseType<ProblemDetails>(404, Description = "There will be no list item if it does not exist in the todo list.")]
        static async Task<Results<Ok<List<TodoItemDto>>, NotFound>> GetTodoItems(ISender sender, Guid listId)
        {
            var response = await sender.Send(new GetTodoItemsQuery(listId));
            return response is null ? TypedResults.NotFound() : TypedResults.Ok(response);
        }

        [ProducesResponseType(201, Description = "Creates new todo item in the todo list.")]
        [ProducesResponseType<ProblemDetails>(400, Description = "When it failed to create new item in the todo list.")]
        static async Task<Results<Ok, BadRequest>> CreateTodoItem(ISender sender, CreateTodoItemCommand command)
        {
            var response = await sender.Send(command);
            return response is not null ? TypedResults.Ok() : TypedResults.BadRequest();
        }

        [ProducesResponseType(200, Description = "When it successfully delete the todo item from todo list.")]
        [ProducesResponseType<ProblemDetails>(400, Description = "When it fails to delete the todo item")]
        static async Task<Results<Ok, BadRequest>> DeleteItem(ISender sender, Guid id)
        {
            var response = await sender.Send(new DeleteTodoItemCommand(id));
            return response ? TypedResults.Ok() : TypedResults.BadRequest();
        }

        [ProducesResponseType(200, Description = "When it updates the todo item.")]
        [ProducesResponseType<ProblemDetails>(400, Description = "When it fails to update the todo item.")]
        static async Task<Results<Ok, BadRequest>> UpdateTodoItem(ISender sender, UpdateTodoItemCommand command)
        {
            var response = await sender.Send(command);
            return response ? TypedResults.Ok() : TypedResults.BadRequest();
        }
    }
}
