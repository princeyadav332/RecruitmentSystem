using static System.Net.Mime.MediaTypeNames;

namespace RecruitmentSystem.Models
{
    public class Job
    {
        public Guid? Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CompanyName { get; set; }
        public DateTime? PostedOn { get; set; } = DateTime.UtcNow;
        public int TotalApplications { get; set; }
        public Guid? PostedById { get; set; }
        public User? PostedBy { get; set; }
        public ICollection<Application>? Applications { get; set; }
    }
}
