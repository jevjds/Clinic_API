namespace Clinic_API.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;

        public string MiddleName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string FullName =>$"{FirstName} {MiddleName} {LastName}";

        public string Phone { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public int Age => DateTime.Today.Year - DateOfBirth.Year;

        public string Gender { get; set; } = string.Empty;






    }
}
