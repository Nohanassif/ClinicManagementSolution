using ClinicManagement.Entities.Enums;

namespace ClinicManagement.Entities.Doctors
{
    public class UpdateDoctorDto
    {

        public string FullName { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public Gender Gender { get; set; }
        public bool IsActive { get; set; }
        public int ClinicId { get; set; }
    }
}
