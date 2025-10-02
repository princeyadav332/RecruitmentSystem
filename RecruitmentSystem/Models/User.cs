using static System.Runtime.InteropServices.JavaScript.JSType;
using System.ComponentModel.DataAnnotations;

namespace RecruitmentSystem.Models
{
    public enum UserType { Admin, Applicant }

    public class User
    {
        public Guid Id { get; set; }
        [Required] public string Name { get; set; }
        [Required] public string Email { get; set; }
        [Required] public string PasswordHash { get; set; }
        public string Address { get; set; }
        public UserType UserType { get; set; }
        public string ProfileHeadline { get; set; }
        public Profile Profile { get; set; }
    }
}
