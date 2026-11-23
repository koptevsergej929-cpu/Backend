using AutoMapper;
using TestingPlatform.API.Requests.Group;
using TestingPlatform.API.Requests.User;
using TestingPlatform.API.Responses.Group;
using TestingPlatform.API.Responses.User;
using TestingPlatform.Application.Dtos;

namespace TestingPlatform.API.Mappings
{
    public class GroupProfile : Profile
    {
        public GroupProfile()
        {
            // Dto -> Response
            CreateMap<GroupDto, GroupResponse>();

            CreateMap<UserDto, UserResponse>();
            CreateMap<CreateUserRequest, UserDto>();
            CreateMap<UpdateUserRequest, UserDto>();

            // Request -> Dto
            CreateMap<CreateGroupRequest, GroupDto>()
                .ForMember(d => d.Direction, o => o.MapFrom(s => s.DirectionId > 0 ? new DirectionDto { Id = s.DirectionId } : null))
                .ForMember(d => d.Course, o => o.MapFrom(s => s.CourseId > 0 ? new CourseDto { Id = s.CourseId } : null))
                .ForMember(d => d.Project, o => o.MapFrom(s => s.ProjectId > 0 ? new ProjectDto { Id = s.ProjectId } : null));

            CreateMap<UpdateGroupRequest, GroupDto>()
                .ForMember(d => d.Direction, o => o.MapFrom(s => s.DirectionId > 0 ? new DirectionDto { Id = s.DirectionId } : null))
                .ForMember(d => d.Course, o => o.MapFrom(s => s.CourseId > 0 ? new CourseDto { Id = s.CourseId } : null))
                .ForMember(d => d.Project, o => o.MapFrom(s => s.ProjectId > 0 ? new ProjectDto { Id = s.ProjectId } : null));
        }
    }
}
