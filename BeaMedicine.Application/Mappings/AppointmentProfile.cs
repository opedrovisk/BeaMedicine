using AutoMapper;
using BeaMedicine.Application.DTOs;
using BeaMedicine.Domain.Entities;

namespace BeaMedicine.Application.Mappings
{
    public class AppointmentProfile : Profile
    {
        public AppointmentProfile()
        {
            CreateMap<Appointment, AppointmentDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}