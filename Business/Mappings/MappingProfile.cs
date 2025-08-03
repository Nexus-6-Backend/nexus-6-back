using AutoMapper;
using Core.DTOs;
using Core.Entities;

namespace Business.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.Name));
            CreateMap<User, CreateUserDto>().ReverseMap();
            CreateMap<User, UpdateUserDto>().ReverseMap();

            // Role mappings
            CreateMap<Role, RoleDto>().ReverseMap();
            CreateMap<Role, CreateRoleDto>().ReverseMap();
            CreateMap<Role, UpdateRoleDto>().ReverseMap();

            // Image mappings
            CreateMap<Image, ImageDto>().ReverseMap();
            CreateMap<Image, CreateImageDto>().ReverseMap();
            CreateMap<Image, UpdateImageDto>().ReverseMap();

            // Translation mappings
            CreateMap<Translation, TranslationDto>().ReverseMap();
            CreateMap<Translation, CreateTranslationDto>().ReverseMap();
            CreateMap<Translation, UpdateTranslationDto>().ReverseMap();

            // Exercise mappings
            CreateMap<Exercise, ExerciseDto>().ReverseMap();
            CreateMap<Exercise, CreateExerciseDto>().ReverseMap();
            CreateMap<Exercise, UpdateExerciseDto>().ReverseMap();

            // Book mappings
            CreateMap<Book, BookDto>().ReverseMap();
            CreateMap<Book, CreateBookDto>().ReverseMap();
            CreateMap<Book, UpdateBookDto>().ReverseMap();

            // Bookmark mappings
            CreateMap<Bookmark, BookmarkDto>().ReverseMap();
            CreateMap<Bookmark, CreateBookmarkDto>().ReverseMap();
            CreateMap<Bookmark, UpdateBookmarkDto>().ReverseMap();

            // BookImage mappings
            CreateMap<BookImage, BookImageDto>().ReverseMap();
            CreateMap<BookImage, CreateBookImageDto>().ReverseMap();
            CreateMap<BookImage, UpdateBookImageDto>().ReverseMap();
        }
    }
} 