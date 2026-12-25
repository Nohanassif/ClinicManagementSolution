using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Doctors;

namespace ClinicManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinics();
            MapDoctors();
        }

        private void MapClinics()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }

        private void MapDoctors()
        {
            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Clinic.Name));

            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
    }
}
