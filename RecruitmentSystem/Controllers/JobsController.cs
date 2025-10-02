using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RecruitmentSystem.Data;
using RecruitmentSystem.Models;
using System.Security.Claims;

namespace RecruitmentSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Both Admin & Applicant can see jobs
    public class JobsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public JobsController(AppDbContext context)
        {
            _context = context;
        }

        //Get all jobs
        [HttpGet("jobs")]
        public IActionResult GetJobs()
        {
            var jobs = _context.Jobs.ToList();
            return Ok(jobs);
        }

        //Apply for a job
        [HttpPost("apply")]
        [Authorize(Roles = "Applicant")]
        public IActionResult ApplyToJob([FromQuery] Guid jobId)
        {
            var job = _context.Jobs.FirstOrDefault(j => j.Id == jobId);
            if (job == null) return NotFound("Job not found.");

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (_context.Applications.Any(a => a.JobId == jobId && a.ApplicantId == userId))
                return BadRequest("Already applied to this job.");

            var application = new Application
            {
                Id = Guid.NewGuid(),
                JobId = jobId,
                ApplicantId = userId,
                AppliedOn = DateTime.UtcNow
            };

            _context.Applications.Add(application);
            job.TotalApplications++;
            _context.SaveChanges();

            return Ok("Applied successfully.");
        }
    }
}
