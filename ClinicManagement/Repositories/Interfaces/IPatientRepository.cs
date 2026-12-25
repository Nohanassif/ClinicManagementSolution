using ClinicManagement.Entities.Patients;

namespace ClinicManagement.Repositories.Interfaces
{
    public interface IPatientRepository : IGenericRepository<Patient>
    {
        Task<bool> PhoneExistsAsync(string phone, int? excludeId = null, CancellationToken ct = default);
    }
}
