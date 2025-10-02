namespace RecruitmentSystem.Models
{
    public class Profile
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public User Applicant { get; set; }
        public string ResumeFilePath { get; set; }
        public string? Skills { get; set; }
        public string? Education { get; set; }
        public string? Experience { get; set; }
        public string? Phone { get; set; }
    }

}
