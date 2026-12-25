using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Entities.Patients;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IMapper _mapper;

    public PatientService(IPatientRepository patientRepository, IMapper mapper)
    {
        _patientRepository = patientRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PatientDto>> GetAllAsync(CancellationToken ct = default)
    {
        var patients = await _patientRepository.GetAllAsync(ct);
        return _mapper.Map<IReadOnlyList<PatientDto>>(patients);
    }

    public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, ct);
        return patient is null ? null : _mapper.Map<PatientDto>(patient);
    }

    public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
    {
        if (await _patientRepository.PhoneExistsAsync(dto.Phone, ct: ct))
            throw new ConflictException($"A patient with phone '{dto.Phone}' already exists.");

        var patient = _mapper.Map<Patient>(dto);
        await _patientRepository.AddAsync(patient, ct);
   

        return _mapper.Map<PatientDto>(patient);
    }

    public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, ct);
        if (patient is null)
            return false;

        if (await _patientRepository.PhoneExistsAsync(dto.Phone, excludeId: id, ct: ct))
            throw new ConflictException($"Another patient already uses phone '{dto.Phone}'.");

        _mapper.Map(dto, patient);
        await _patientRepository.UpdateAsync(patient, ct);


        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var patient = await _patientRepository.GetByIdAsync(id, ct);
        if (patient is null)
            return false;

        await _patientRepository.DeleteAsync(patient, ct);


        return true;
    }
}
