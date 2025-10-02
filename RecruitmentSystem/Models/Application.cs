namespace RecruitmentSystem.Models
{
    public class Application
    {
        public Guid Id { get; set; }
        public Guid JobId { get; set; }
        public Job Job { get; set; }
        public Guid ApplicantId { get; set; }
        public User Applicant { get; set; }
        public DateTime AppliedOn { get; set; } = DateTime.UtcNow;
    }
}
