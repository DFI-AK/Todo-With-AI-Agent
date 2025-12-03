using AutoMapper;
using Microsoft.SemanticKernel;
using System.ComponentModel;
using Todo.Domain.Entities;
using Todo.Infrastructure.Repositories;
using Todo.Libraries.Models;

namespace Todo.Infrastructure.Plugins
{
    internal sealed class TodoItemPlugin(TodoItemRepository todoItemRepository, TodoListRepository todoListRepository, IMapper mapper)
    {
        private readonly TodoItemRepository _todoItemRepository = todoItemRepository;
        private readonly TodoListRepository _todoListRepository = todoListRepository;
        private readonly IMapper _mapper = mapper;

        [KernelFunction, Description("Create new todo items into the todo list.")]
        public async ValueTask<AiResponse> CreateItemAsync(
            [Description("Todo item object, to create new todo item in the specific list.")] TodoItemDto request)
        {
            var entity = _mapper.Map<TodoItem>(request);

            if (entity == null) return new AiResponse()
            {
                TextResponse = "Failed to mapping the DTO to entity."
            };

            var response = await _todoItemRepository.CreateAsync(entity);

            if (response == null) return new AiResponse() { TextResponse = "Failed to create new item." };

            return new()
            {
                TextResponse = "Todo list item is created successfully.",
            };
        }

        [KernelFunction, Description("Read all, or specific list item along with list items if the list id is not null.")]
        public async ValueTask<AiResponse> ReadAllAsync([Description("Todo List id (Optional)")] Guid? listId)
        {
            List<TodoListDto> items = [];
            if (listId.HasValue)
            {
                var list = await _todoListRepository.ReadAllAsync(listId.Value);

                if (list is null)
                {
                    return new()
                    {
                        TextResponse = "Failed to get the list items"
                    };
                }

                items.AddRange(_mapper.Map<IEnumerable<TodoListDto>>(list));

                return new()
                {
                    Todos = items
                };
            }

            var data = await _todoListRepository.ReadAllAsync();

            if (data is null) return new AiResponse()
            {
                TextResponse = "No data founded."
            };

            items.AddRange(_mapper.Map<IEnumerable<TodoListDto>>(data));

            return new()
            {
                Todos = items,
            };
        }

        [KernelFunction, Description("Update the todo item of a specific todo list, the specific list id is in this TodoItemDto")]
        public async ValueTask<AiResponse> UpdateItemAsync(
            [Description("Updated object data for the todo item to update in the specific todo list item")] TodoItemDto request)
        {
            var updates = _mapper.Map<TodoItem>(request);

            var entity = await _todoItemRepository.UpdateAsync(updates);

            if (!entity)
            {
                return new()
                {
                    TextResponse = "Failed to update the todo item"
                };
            }

            return new()
            {
                TextResponse = "Todo item successfully updated."
            };
        }

        [KernelFunction, Description("Delete the todo item from the specific list.")]
        public async ValueTask<AiResponse> DeleteItemAsync([Description("Item id")] Guid id)
        {
            var entity = await _todoItemRepository.DeleteAsync(id);

            return entity
                ? new()
                {
                    TextResponse = "Todo item deleted successfully."
                }
                : new()
                {
                    TextResponse = "Failed to delete the todo item."
                };
        }
    }
}
