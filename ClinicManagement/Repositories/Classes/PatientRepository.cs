using ClinicManagement.Contexts;
using ClinicManagement.Entities.Patients;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repositories.Classes;

public class PatientRepository : GenericRepository<Patient>, IPatientRepository
{
    public PatientRepository(ClinicDbContext context) : base(context) { }

    public Task<bool> PhoneExistsAsync(string phone, int? excludeId = null, CancellationToken ct = default)
        => _set.AsNoTracking()
                 .AnyAsync(p => p.Phone == phone && (!excludeId.HasValue || p.Id != excludeId.Value), ct);
}
