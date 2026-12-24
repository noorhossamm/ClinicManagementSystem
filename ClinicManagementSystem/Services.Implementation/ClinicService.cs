using AutoMapper;
using ClinicManagementSystem.DTOs.ClinicDTOs;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Contract;
using ClinicManagementSystem.Services.Contract;

namespace ClinicManagementSystem.Services.Implementation
{
    public class ClinicService : IClinicService
    {
        //happy scenario based
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic> clinicRepository,IMapper mapper)
        {
          _clinicRepository = clinicRepository;
          _mapper = mapper;
        }
        public async Task<bool> ChangeClinicStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);

            if (clinic is null)
                return false;

            clinic.IsActive = dto.IsActive;
            clinic.UpdatedAt = DateTime.Now;


            return await _clinicRepository.UpdateAsync(ct) > 0;
               
           
        }

        public async Task<ClinicDto> CreateClinicAsync(CreateClinicDto dt0, CancellationToken ct = default)
        {

            //Success Scenario [name is unique]

            var clinicToCreate = _mapper.Map< Clinic>(dt0);  //detached

            await _clinicRepository.AddAsync(clinicToCreate, ct);

            return _mapper.Map< ClinicDto>(clinicToCreate);




        }

        public async Task<bool> DeleteClinicAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct); 
            if (clinic is null)
                return false;

            var result = await _clinicRepository.DeleteAsync(clinic, ct);
            return result > 0;
        }

        public async Task<IEnumerable<ClinicDto>> GetAllClinicsAsync(CancellationToken ct = default)
        {
            //Get All Clinics from DB [clinic]
            var clinics = await _clinicRepository.GetAllAsync(ct);
            //Mapping
            return _mapper.Map< IEnumerable<ClinicDto>>(clinics);
        }

        public async Task<ClinicDto?> GetClinicByIdAsync(int id, CancellationToken ct = default)
        {
            //Get Clinic By Id from Db [Clinic]
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null)
                return null;

            //mapping to clinic dto
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateClinicAsync(int id,UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);

            if (clinic is null)
                return false;

            _mapper.Map(dto, clinic);

            clinic.UpdatedAt = DateTime.Now;

            return await _clinicRepository.UpdateAsync(ct) > 0;

            


        }
    }
}
