using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentSystem.Data;
using RecruitmentSystem.Models;
using System.Security.Claims;

namespace RecruitmentSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        //Create Job
        [HttpPost("job")]
        public IActionResult CreateJob([FromBody] Job jobRequest)
        {
            var adminId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var job = new Job
            {
                Id = Guid.NewGuid(),
                Title = jobRequest.Title,
                Description = jobRequest.Description,
                CompanyName = jobRequest.CompanyName,
                PostedById = adminId,
                PostedOn = DateTime.UtcNow,
                TotalApplications = 0
            };

            _context.Jobs.Add(job);
            _context.SaveChanges();

            return Ok(new { Message = "Job created successfully", JobId = job.Id });
        }

        //Get Job by Id
        [HttpGet("job/{id}")]
        public IActionResult GetJob(Guid id)
        {
            var job = _context.Jobs.Include(j => j.Applications).ThenInclude(a => a.Applicant).FirstOrDefault(j => j.Id == id);

            if (job == null) return NotFound("Job not found.");

            return Ok(new
            {
                job.Id,
                job.Title,
                job.Description,
                job.CompanyName,
                job.PostedOn,
                job.TotalApplications,
                Applicants = job.Applications.Select(a => new
                {
                    a.Applicant.Id,
                    a.Applicant.Name,
                    a.Applicant.Email,
                    a.AppliedOn
                })
            });
        }

        //Get all Applicants List
        [HttpGet("applicants")]
        public IActionResult GetAllApplicants()
        {
            var applicants = _context.Users
                .Where(u => u.UserType == UserType.Applicant)
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Email,
                    u.ProfileHeadline
                }).ToList();

            return Ok(applicants);
        }

        //Get Applicant Details by Id 
        [HttpGet("applicant/{id}")]
        public IActionResult GetApplicantById(Guid id)
        {
            var applicant = _context.Users
                .Include(u => u.Profile)
                .FirstOrDefault(u => u.Id == id && u.UserType == UserType.Applicant);

            if (applicant == null) return NotFound("Applicant not found.");

            return Ok(new
            {
                applicant.Id,
                applicant.Name,
                applicant.Email,
                applicant.Address,
                applicant.ProfileHeadline,
                ResumePath = applicant.Profile?.ResumeFilePath,
                applicant.Profile?.Skills,
                applicant.Profile?.Education,
                applicant.Profile?.Experience,
                applicant.Profile?.Phone
            });
        }
    }
}
