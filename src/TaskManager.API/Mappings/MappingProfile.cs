using AutoMapper;
using TaskManager.API.DTOs;
using TaskManager.API.Models;

namespace TaskManager.API.Mappings;

/// <summary>
/// AutoMapper profile - maps between domain models and DTOs.
/// Interview topic: Why DTOs? Avoid over-posting attacks, shape API responses, decouple domain from API.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // TaskItem -> TaskItemDto
        CreateMap<TaskItem, TaskItemDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => src.Priority.ToString()))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null))
            .ForMember(dest => dest.CategoryColorHex, opt => opt.MapFrom(src => src.Category != null ? src.Category.ColorHex : null));

        // CreateTaskDto -> TaskItem
        CreateMap<CreateTaskDto, TaskItem>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Enum.Parse<Models.TaskStatus>(src.Status, true)))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => Enum.Parse<TaskPriority>(src.Priority, true)))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        // UpdateTaskDto -> TaskItem
        CreateMap<UpdateTaskDto, TaskItem>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Enum.Parse<Models.TaskStatus>(src.Status, true)))
            .ForMember(dest => dest.Priority, opt => opt.MapFrom(src => Enum.Parse<TaskPriority>(src.Priority, true)))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));

        // Category -> CategoryDto
        CreateMap<Category, CategoryDto>()
            .ForMember(dest => dest.TaskCount, opt => opt.MapFrom(src => src.Tasks.Count));
    }
}
