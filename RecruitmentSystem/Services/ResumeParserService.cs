using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RecruitmentSystem.Models;
using RecruitmentSystem.Models.Entity;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace RecruitmentSystem.Services
{
    public class ResumeParserService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public ResumeParserService(IConfiguration config)
        {
            _config = config;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _config["ResumeParser:ApiKey"]);
        }

        public async Task<Profile> ParseResumeAsync(string filePath, Profile profile)
        {
            if (profile == null)
                profile = new Profile();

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

            profile.Applicant.Name = profile.Applicant.Name ?? "";
            profile.Applicant.Email = profile.Applicant.Email ?? "";
            profile.Applicant.Address = profile.Applicant.Address ?? "";
            profile.Phone = profile.Phone ?? "";
            profile.Skills = profile.Skills ?? "";
            profile.Education = profile.Education ?? "";
            profile.Experience = profile.Experience ?? "";

            if (!File.Exists(filePath))
                return profile;

            var form = new MultipartFormDataContent();

            try
            {
                using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                form.Add(new StreamContent(fileStream), "file", Path.GetFileName(filePath));

                var response = await _httpClient.PostAsync(_config["ResumeParser:BaseUrl"], form);

                if (!response.IsSuccessStatusCode)
                    return profile;

                var result = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(result))
                    return profile;

                using var jsonDoc = JsonDocument.Parse(result);
                var root = jsonDoc.RootElement;

                if (!root.TryGetProperty("data", out var data))
                    return profile;

                if (data.TryGetProperty("name", out var nameElement) &&
                    nameElement.ValueKind == JsonValueKind.Object &&
                    nameElement.TryGetProperty("raw", out var rawName) &&
                    rawName.ValueKind == JsonValueKind.String)
                {
                    profile.Applicant.Name = rawName.GetString() ?? "";
                }

                if (data.TryGetProperty("emails", out var emailsElement) &&
                    emailsElement.ValueKind == JsonValueKind.Array &&
                    emailsElement.GetArrayLength() > 0)
                {
                    var email = emailsElement[0];
                    if (email.ValueKind == JsonValueKind.String)
                        profile.Applicant.Email = email.GetString() ?? "";
                }

                if (data.TryGetProperty("phoneNumbers", out var phonesElement) &&
                    phonesElement.ValueKind == JsonValueKind.Array &&
                    phonesElement.GetArrayLength() > 0)
                {
                    var phone = phonesElement[0];
                    if (phone.ValueKind == JsonValueKind.String)
                        profile.Phone = phone.GetString() ?? "";
                }

                if (data.TryGetProperty("location", out var locationElement) &&
                    locationElement.ValueKind == JsonValueKind.Object &&
                    locationElement.TryGetProperty("rawText", out var addressElement) &&
                    addressElement.ValueKind == JsonValueKind.String)
                {
                    profile.Applicant.Address = addressElement.GetString() ?? "";
                }

                if (data.TryGetProperty("skills", out var skillsElement) &&
                    skillsElement.ValueKind == JsonValueKind.Array)
                {
                    var skillList = new List<string>();
                    foreach (var skill in skillsElement.EnumerateArray())
                    {
                        if (skill.ValueKind == JsonValueKind.Object &&
                            skill.TryGetProperty("name", out var skillName) &&
                            skillName.ValueKind == JsonValueKind.String)
                        {
                            var skillValue = skillName.GetString();
                            if (!string.IsNullOrEmpty(skillValue))
                                skillList.Add(skillValue);
                        }
                    }
                    profile.Skills = string.Join(", ", skillList);
                }

                if (data.TryGetProperty("education", out var educationElement) &&
                    educationElement.ValueKind == JsonValueKind.Array)
                {
                    var educationList = new List<string>();
                    foreach (var edu in educationElement.EnumerateArray())
                    {
                        if (edu.ValueKind == JsonValueKind.Object &&
                            edu.TryGetProperty("rawText", out var eduText) &&
                            eduText.ValueKind == JsonValueKind.String)
                        {
                            var eduValue = eduText.GetString();
                            if (!string.IsNullOrEmpty(eduValue))
                                educationList.Add(eduValue);
                        }
                    }
                    profile.Education = string.Join("; ", educationList);
                }

                if (data.TryGetProperty("workExperience", out var expElement) &&
                    expElement.ValueKind == JsonValueKind.Array)
                {
                    var experienceList = new List<string>();
                    foreach (var exp in expElement.EnumerateArray())
                    {
                        if (exp.ValueKind == JsonValueKind.Object &&
                            exp.TryGetProperty("rawText", out var expText) &&
                            expText.ValueKind == JsonValueKind.String)
                        {
                            var expValue = expText.GetString();
                            if (!string.IsNullOrEmpty(expValue))
                                experienceList.Add(expValue);
                        }
                    }
                    profile.Experience = string.Join("; ", experienceList);
                }
            }
            catch (Exception ex)
            {
                profile.Applicant.Name = "";
                profile.Applicant.Email = "";
                profile.Applicant.Address = "";
                profile.Phone = "";
                profile.Skills = "";
                profile.Education = "";
                profile.Experience = "";
            }

            return profile;
        }
    }
}
