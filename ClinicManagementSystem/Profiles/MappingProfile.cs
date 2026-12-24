using AutoMapper;
using ClinicManagementSystem.DTOs.ClinicDTOs;
using ClinicManagementSystem.DTOs.DoctorDTOs;
using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {

        public MappingProfile()
        {
            MapClinic();
            MapDoctor();
        }


        private void MapClinic()
        {
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();

            CreateMap<Clinic, ClinicDto>();
        }

        private void MapDoctor()
        {
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
            CreateMap<Doctor, DoctorDto>();

        }


    }
}
