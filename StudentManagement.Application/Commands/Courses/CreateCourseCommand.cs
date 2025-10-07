using MediatR;
using StudentManagement.Application.DTOs.CourseDtos;
using StudentManagement.Domain.Enums;

public class CreateCourseCommand : IRequest<CourseDetailsDto>
{
    public CreateCourseDto Dto { get; set; }
    public Operations Operation { get; set; }

    public CreateCourseCommand(CreateCourseDto dto, Operations operation)
    {
        Dto = dto;
        Operation = operation;
    }
}