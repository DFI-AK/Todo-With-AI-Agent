using AutoMapper;
using Microsoft.SemanticKernel;
using System.ComponentModel;
using Todo.Infrastructure.Repositories;
using Todo.Libraries.Models;

namespace Todo.Infrastructure.Plugins
{
    public sealed class TodoListPlugin(TodoListRepository repository, IMapper mapper)
    {
        private readonly TodoListRepository _repository = repository;
        private readonly IMapper _mapper = mapper;

        [KernelFunction, Description("Create new todo list, if title is provided")]
        public async ValueTask<string> CreateTodoListAsync([Description("New title")] string title)
        {
            var entity = await _repository.CreateAsync(new()
            {
                Title = title,
            });

            if (entity == null)
            {
                return "Failed to create Todo list.";
            }

            return "Todo list is created successfully.";
        }

        [KernelFunction, Description("Get all, or single if list id is not null")]
        public async ValueTask<IEnumerable<TodoListDto>> ReadAllAsync([Description("List id (Optional)")] string? listId)
        {
            List<TodoListDto> result = [];

            if (!string.IsNullOrEmpty(listId))
            {
                var parseId = Guid.TryParse(listId, out var id);
                var item = await _repository.ReadAsync(id);

                if (item is null) return result;

                result.Add(_mapper.Map<TodoListDto>(item));
                return result;
            }

            var list = await _repository.ReadAllAsync();

            result.AddRange(_mapper.Map<List<TodoListDto>>(list));

            return result;
        }

        [KernelFunction, Description("Update the specific todo list based on the list id.")]
        public async ValueTask<string> UpdateTodoListAsync([Description("Todo list id")] string listId, [Description("New title")] string title)
        {
            var parseId = Guid.TryParse(listId, out var id);
            var item = await _repository.ReadAsync(id);

            if (item is null) return "Failed to update the todo list";

            item.Title = title;

            var result = await _repository.UpdateAsync(item);

            return result ? "Todo list is updated successfully." : "Failed to update the todo list.";
        }

        [KernelFunction, Description("Delete the specific todo list based on the list id.")]
        public async ValueTask<string> DeleteTodoList([Description("List id of todo list")] string listId)
        {
            var parseId = Guid.TryParse(listId, out var id);

            var result = await _repository.DeleteAsync(id);

            return result ? "Todo list deleted successfully" : "Failed to delete the todo list";
        }
    }
}
