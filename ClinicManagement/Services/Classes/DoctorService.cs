using AutoMapper;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Doctors;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public DoctorService(
            IGenericRepository<Doctor> doctorRepository,
            IGenericRepository<Clinic> clinicRepository,
            IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            return doctor is null ? null : _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(dto.ClinicId, ct);
            if (clinic is null)
                throw new KeyNotFoundException($"Clinic with id {dto.ClinicId} was not found.");

            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null)
                return false;

            var clinic = await _clinicRepository.GetByIdAsync(dto.ClinicId, ct);
            if (clinic is null)
                throw new KeyNotFoundException($"Clinic with id {dto.ClinicId} was not found.");

            _mapper.Map(dto, doctor);
            await _doctorRepository.UpdateAsync(doctor, ct);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null)
                return false;

            return await _doctorRepository.DeleteAsync(doctor, ct) > 0;
        }
    }
}
