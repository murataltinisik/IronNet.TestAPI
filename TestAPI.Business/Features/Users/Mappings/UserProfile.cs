using AutoMapper;
using IronNet.Core.Pagination;
using TestAPI.Business.Features.Users.Commands.Create;
using TestAPI.Business.Features.Users.Commands.Delete;
using TestAPI.Business.Features.Users.Commands.Restore;
using TestAPI.Business.Features.Users.Commands.Update;
using TestAPI.Business.Features.Users.Queries.GetLookup;
using TestAPI.Business.Features.Users.Queries.GetPaginate;
using TestAPI.Entity;

namespace TestAPI.Business.Features.Users.Mappings;

public class UserProfile : Profile
{
    public UserProfile()
    {
        // CreateUserCommand → User entity
        // The command and responses say FirstName / LastName, the entity Name / Surname: without these
        // a new user was saved with empty names and both responses showed them empty.
        CreateMap<CreateUserCommand, User>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.Surname, opt => opt.MapFrom(src => src.LastName));

        // User entity → CreateUserResponse
        CreateMap<User, CreateUserResponse>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Surname));

        // User entity → UpdateUserResponse
        CreateMap<User, UpdateUserResponse>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Surname));
        CreateMap<UpdateUserCommand, User>().ReverseMap();
        
        // User entity → DeleteUserResponse
        CreateMap<User, DeleteUserResponse>();

        // User entity → RestoreUserResponse
        CreateMap<User, RestoreUserResponse>();

        // User entity → GetPaginateUserQueryItemDto
        // The entity says Name / Surname / IsEmailConfirmed, the list item FirstName / LastName /
        // EmailConfirmed: without these the list showed empty names and every e-mail unconfirmed.
        CreateMap<User, GetPaginateUserQueryItemDto>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Surname))
            .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => src.IsEmailConfirmed));

        // User entity → GetLookupUserQueryItemDto (FullName computed from FirstName + LastName)
        CreateMap<User, GetLookupUserQueryItemDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.Name} {src.Surname}"));
        CreateMap<Paginate<User, Guid>, PaginateResponse<GetPaginateUserQueryItemDto>>();
    }
}