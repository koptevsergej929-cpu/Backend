using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Models;

namespace TestingPlatform.Infrastructure.Mapping
{
    public class TestProfile : Profile
    {
        public TestProfile()
        {
            // Из БД в Dto
            CreateMap<Test, TestDto>();

            // Из Dto в БД (игнорируем навигационные свойства, чтобы не создавать дубликаты)
            CreateMap<TestDto, Test>()
                .ForMember(d => d.Questions, o => o.Ignore())
                .ForMember(d => d.Students, o => o.Ignore())
                .ForMember(d => d.Projects, o => o.Ignore())
                .ForMember(d => d.Courses, o => o.Ignore())
                .ForMember(d => d.Groups, o => o.Ignore())
                .ForMember(d => d.Directions, o => o.Ignore());
        }
    }
}
