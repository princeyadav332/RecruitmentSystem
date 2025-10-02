using System.ComponentModel.DataAnnotations;

namespace RecruitmentSystem.Models.Entity
{
    public class Signup
    {
        [Required] public string Name { get; set; }
        [Required, EmailAddress] public string Email { get; set; }
        [Required] public string Password { get; set; }
        [Required] public UserType UserType { get; set; }
        public string Address { get; set; }
        public string ProfileHeadline { get; set; }
    }
}
