using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;

namespace ClinicManagement.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();

            CreateMap<Doctor, DoctorDto>()
                .ForMember(d => d.Title, opt => opt.MapFrom(src => src.Title.ToString()))
                .ForMember(d => d.ClinicName, opt => opt.MapFrom(src => src.Clinic != null ? src.Clinic.Name : null));
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
    }
}
