using ClinicManagementSystem.DTOs.DoctorDTOs;

namespace ClinicManagementSystem.Services.Contract
{
    public interface IDoctorService
    {
        public Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync(CancellationToken ct=default);

        public Task<DoctorDto?> GetDoctorByIdAsync(int id, CancellationToken ct = default);

        public Task<DoctorDto> CreateDoctorAsync(CreateDoctorDto doctor, CancellationToken ct = default);

        public Task<bool> UpdateDoctorAsync(int id,UpdateDoctorDto doctor, CancellationToken ct = default);

        public Task<bool> DeleteDoctorAsync(int id , CancellationToken ct = default);
        
    }
}
