using System.Reflection;
using ClinicManagement.Entities.Enums;

namespace ClinicManagement.Entities
{
    public class Doctor : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public Gender Gender { get; set; }
        public bool IsActive { get; set; } = true;

        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = null!;
    }
}
