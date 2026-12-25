using ClinicManagement.Entities.Enums;

namespace ClinicManagement.Entities.Patients
{
    public class Patient : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
    }
}
