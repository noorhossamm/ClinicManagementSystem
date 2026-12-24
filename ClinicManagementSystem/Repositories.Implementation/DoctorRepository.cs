using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Contract;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ClinicManagementSystem.Repositories.Implementation
{
    public class DoctorRepository: GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctorsAsync(CancellationToken ct = default)
        {
           return await  _Set.AsNoTracking()
                .Include(d => d.Clinic)
            .ToListAsync(ct);
        }

        public async Task<Doctor?> GetDoctorWithClinicAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Doctors
                .AsNoTracking().Include(d => d.Clinic)
                .FirstOrDefaultAsync(d => d.Id == id, ct);
        }
    }
}
