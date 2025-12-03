using Todo.Domain.Entities;
using Todo.Libraries.Models;

namespace Todo.Application.Common.Mappings
{
    internal sealed class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<TodoList, TodoListDto>()
                .ForMember(dest => dest.Id, o => o.MapFrom(src => src.Id.ToString()))
                .ForMember(dest => dest.Items, o => o.MapFrom(src => src.TodoItems))
                .ReverseMap();

            CreateMap<TodoItem, TodoItemDto>()
                .ForMember(dest => dest.Done, o => o.MapFrom(src => src.IsCompleted))
                .ReverseMap();
        }
    }
}
