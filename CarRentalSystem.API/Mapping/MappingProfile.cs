using AutoMapper;
using CarRentalSystem.Core.DTOs;
using CarRentalSystem.Core.Entities;

namespace CarRentalSystem.API.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>();

        CreateMap<User, UserProfileDto>();

        CreateMap<RegisterRequestDto, User>();

        CreateMap<User, RegisterResponseDto>()
            .ForMember(
                dest => dest.UserId,
                opt => opt.MapFrom(src => src.Id));

        CreateMap<User, LoginResponseDto>()
            .ForMember(
                dest => dest.UserId,
                opt => opt.MapFrom(src => src.Id));

        CreateMap<CreateCarDto, Car>();

        CreateMap<UpdateCarDto, Car>()
            .ForAllMembers(opts =>
                opts.Condition((src, dest, srcMember) =>
                    srcMember != null));

        CreateMap<Car, CarDetailsDto>();

        CreateMap<Car, CarListDto>();

        CreateMap<Car, CarPopularityDto>()
            .ForMember(
                dest => dest.CarId,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(
                dest => dest.BookingCount,
                opt => opt.MapFrom(src => src.Bookings.Count));

        CreateMap<Payment, PaymentResponseDto>()
            .ForMember(
                dest => dest.PaymentId,
                opt => opt.MapFrom(src => src.Id));

        CreateMap<CreateFeedbackDto, Feedback>();

        CreateMap<Feedback, FeedbackResponseDto>()
            .ForMember(
                dest => dest.UserName,
                opt => opt.MapFrom(src =>
                    src.User == null
                        ? string.Empty
                        : $"{src.User.FirstName} {src.User.LastName}".Trim()));

        CreateMap<CreateMaintenanceDto, MaintenanceRecord>();

        CreateMap<MaintenanceRecord, MaintenanceResponseDto>();

        CreateMap<MaintenanceRecord, MaintenanceDto>();
    }
}
    