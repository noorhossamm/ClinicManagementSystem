using AutoMapper;
using ClinicManagementSystem.DTOs.DoctorDTOs;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Contract;
using ClinicManagementSystem.Services.Contract;
using System.Collections;

namespace ClinicManagementSystem.Services.Implementation
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepository ,IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }
        public async Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto doctor, CancellationToken ct = default)
        {
            var result = _mapper.Map<CreateDoctorDto, Doctor>(doctor);

            await _doctorRepository.AddAsync(result, ct);

            return _mapper.Map<DoctorDto>(result);
        }

        public async Task<bool> DeleteDoctorAsync(int id, CancellationToken ct = default)
        {
           var doctor = await _doctorRepository.GetByIdAsync(id,ct);
            if (doctor is null)
                return false;
            return await  _doctorRepository.DeleteAsync(doctor,ct) > 0;

        }

        public async Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync(CancellationToken ct = default)
        {
           var doctors = await  _doctorRepository.GetAllDoctorsAsync(ct);
           return  _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetDoctorByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null)
                return null;
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDto doctor, CancellationToken ct = default)
        {
            var result = await _doctorRepository.GetByIdAsync(id, ct);
            if (result is null)
                return false;

            _mapper.Map(doctor, result);

            result.UpdatedAt = DateTime.Now;

            return await _doctorRepository.UpdateAsync(ct) > 0;
        }
    }
}
