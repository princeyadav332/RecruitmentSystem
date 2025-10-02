using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecruitmentSystem.Data;
using RecruitmentSystem.Models;
using RecruitmentSystem.Services;
using System.Security.Claims;

namespace RecruitmentSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Applicant")]
    public class ApplicantController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly ResumeParserService _resumeParser;

        public ApplicantController(AppDbContext context, IWebHostEnvironment env, ResumeParserService resumeParser)
        {
            _context = context;
            _env = env;
            _resumeParser = resumeParser;
        }
        [HttpPost("uploadResume")]
        public async Task<IActionResult> UploadResume(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (extension != ".pdf" && extension != ".docx")
                return BadRequest("Only PDF and DOCX files are allowed.");

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized("Invalid user identity.");

            // Verify user
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
                return BadRequest("User not found in database.");

            var uploadsPath = Path.Combine(_env.ContentRootPath, "Uploads");
            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var profile = await _context.Profiles.Include(p => p.Applicant).FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                profile = new Profile
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    ResumeFilePath = filePath,
                    Applicant = new User 
                    {
                        Id = Guid.NewGuid(),
                        Address = "", 
                        Name = "",
                        Email = ""
                    }
                };
                _context.Profiles.Add(profile); 
            }
            else
            {
                profile.ResumeFilePath = filePath;
                if (profile.Applicant == null)
                {
                    profile.Applicant = new User
                    {
                        Id = Guid.NewGuid(),
                        Address = "",
                        Name = "",
                        Email = ""
                    };
                }
                _context.Profiles.Update(profile);
            }
            await _context.SaveChangesAsync(); 

            try
            {
                profile = await _resumeParser.ParseResumeAsync(filePath, profile);
                _context.Profiles.Update(profile); 
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return Ok("Resume uploaded successfully but parsing failed.");
            }

            return Ok(new
            {
                message = "Resume uploaded and parsed successfully.",
                data = new
                {
                    name = profile.Applicant?.Name,
                    email = profile.Applicant?.Email,
                    phone = profile.Phone,
                    address = profile.Applicant?.Address,
                    skills = profile.Skills,
                    education = profile.Education,
                    experience = profile.Experience
                }
            });
        }
    }
}
