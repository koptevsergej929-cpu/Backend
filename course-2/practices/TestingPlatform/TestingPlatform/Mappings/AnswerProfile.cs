using AutoMapper;
using TestingPlatform.API.Requests.Answer;
using TestingPlatform.API.Responses.Answer;
using TestingPlatform.Application.Dtos;

namespace TestingPlatform.API.Mappings
{
    public class AnswerProfile : Profile
    {
        public AnswerProfile()
        {
            CreateMap<AnswerDto, AnswerResponse>();
            CreateMap<CreateAnswerRequest, AnswerDto>();
            CreateMap<UpdateAnswerRequest, AnswerDto>();
        }
    }
}
