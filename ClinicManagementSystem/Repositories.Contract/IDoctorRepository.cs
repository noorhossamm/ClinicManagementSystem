using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Repositories.Contract
{
    public interface IDoctorRepository :IGenericRepository<Doctor>
    {
            Task<IEnumerable<Doctor>> GetAllDoctorsAsync(CancellationToken ct = default);

            Task<Doctor?> GetDoctorWithClinicAsync(int id,CancellationToken ct = default);
        
    }
}
