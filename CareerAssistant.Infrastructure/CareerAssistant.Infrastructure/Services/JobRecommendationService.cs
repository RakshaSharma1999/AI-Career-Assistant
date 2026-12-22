using CareerAssistant.Core.DTOs;
using CareerAssistant.Core.Entities;
using CareerAssistant.Core.IRepositories;
using CareerAssistant.Core.IServices;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CareerAssistant.Infrastructure.Services
{
    /// <summary>
    /// Provides AI-generated job recommendations based on resume content.
    /// </summary>
    public class JobRecommendationService : IJobRecommendationService
    {
        #region Dependencies

        private readonly IJobRecommendationRepository _jobRecommendationRepository;
        private readonly IResumeRepository _resumeRepository;
        private readonly IAiService _aiService;
        private readonly ILogger<JobRecommendationService> _logger;
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="JobRecommendationService"/> class.
        /// </summary>
        /// <param name="jobRecommendationRepository">The repository used to store and retrieve job recommendations.</param>
        /// <param name="logger">The logger used to record service activity and errors.</param>
        /// <param name="resumeRepository">The repository used to retrieve resumes.</param>
        /// <param name="aiService">The service used to generate job recommendations.</param>
        public JobRecommendationService(IJobRecommendationRepository jobRecommendationRepository, 
                                        ILogger<JobRecommendationService> logger,
                                        IResumeRepository resumeRepository,
                                        IAiService aiService)
        {
            _jobRecommendationRepository = jobRecommendationRepository;
            _logger = logger;
            _resumeRepository = resumeRepository;
            _aiService = aiService;
        }

        #endregion

        #region Job Recommendation Generation

        /// <summary>
        /// Generates and stores job recommendations for a resume.
        /// </summary>
        /// <param name="resumeId">The identifier of the resume to analyze.</param>
        /// <returns>The generated recommendations, or <see langword="null"/> if the resume is not found.</returns>
        public async Task<IEnumerable<JobRecommendationDto>?> RecommendAsync(int resumeId)
        {
            // Retrieve the resume before requesting recommendations from the AI service.
            Resume resume = await _resumeRepository.GetByIdAsync(resumeId);
            if(resume == null)
            {
                _logger.LogWarning("Resume {ResumeId} not found for job recommendations", resumeId);
                return null;
            }

            _logger.LogInformation("Finding job recommendations for resume {ResumeId}", resumeId);

            // Generate and deserialize the AI response.
            var aiText = await _aiService.GenerateAsync(BuildPrompt(resume.ExtractedText));

            AiJobResponse? parsed;
            try
            {
                parsed = JsonSerializer.Deserialize<AiJobResponse>(aiText, JsonOptions);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "AI returned invalid JSON for job recommendations of resume {ResumeId}", resumeId);
                throw new InvalidOperationException("The AI returned an answer we could not read. Please try again.");
            }

            if(parsed==null || parsed.Jobs.Count == 0)
            {
                _logger.LogWarning("AI returned no job recommendations for resume {ResumeId}", resumeId);
                throw new InvalidOperationException("The AI returned no job suggestions. Please try again.");
            }

            // Convert the AI recommendations into entities for persistence.
            var entities = parsed.Jobs.Select(job => new JobRecommendation
            {
                ResumeId = resumeId,
                JobTitle = job.JobTitle,
                Reason = job.Reason,
                MatchScore = Math.Clamp(job.MatchScore, 0, 100),
                SkillsToAdd = JsonSerializer.Serialize(job.SkillsToAdd),
                SearchKeywords = job.SearchKeywords
            }).ToList();

            foreach (var entity in entities)
            {
                await _jobRecommendationRepository.AddAsync(entity);
            }

            await _jobRecommendationRepository.SaveChangesAsync();

            _logger.LogInformation("Saved {Count} job recommendations for resume {ResumeId}", entities.Count, resumeId);
            return entities
                 .OrderByDescending(e => e.MatchScore)
                 .Select(MapToDto);
        }

        #endregion

        #region Recommendation Retrieval

        /// <summary>
        /// Retrieves all job recommendations associated with a resume.
        /// </summary>
        /// <param name="resumeId">The identifier of the resume.</param>
        /// <returns>The recommendations associated with the resume.</returns>
        public async Task<IEnumerable<JobRecommendationDto>> GetByResumeIdAsync(int resumeId)
        {
            var items = await _jobRecommendationRepository.GetByResumeIdAsync(resumeId);
            return items.Select(MapToDto);
        }

        #endregion

        #region Prompt Building

        /// <summary>
        /// Builds the prompt used to request job recommendations from the AI service.
        /// </summary>
        /// <param name="resumeText">The extracted text from the resume.</param>
        /// <returns>A formatted job recommendation prompt.</returns>
        private static string BuildPrompt(string resumeText)
        {
            return $$"""
                You are an experienced career advisor and recruiter.
                Read the resume below and suggest 5 job roles that fit this candidate well.
                Reply with JSON only, in exactly this shape:
                {
                  "jobs": [
                    {
                      "jobTitle": "a common job title used on job portals",
                      "reason": "one or two sentences on why this role fits, based on the resume",
                      "matchScore": 85,
                      "skillsToAdd": ["skill that would make the candidate stronger for this role"],
                      "searchKeywords": "short phrase to type into a job search site"
                    }
                  ]
                }

                Rules:
                - matchScore is a whole number from 0 to 100.
                - Base every suggestion on the skills and experience actually in the resume.
                - Suggest realistic roles for the candidate's experience level. Do not suggest senior roles to a junior candidate.
                - Order the jobs from best fit to weakest fit.

                Resume:
                {{resumeText}}
                """;
        }

        #endregion

        #region Result Mapping

        /// <summary>
        /// Converts a job recommendation entity to its DTO representation.
        /// </summary>
        /// <param name="entity">The job recommendation entity.</param>
        /// <returns>The mapped job recommendation DTO.</returns>
        private static JobRecommendationDto MapToDto(JobRecommendation entity)
        {
            return new JobRecommendationDto
            {
                Id = entity.Id,
                ResumeId = entity.ResumeId,
                JobTitle = entity.JobTitle,
                Reason = entity.Reason,
                MatchScore = entity.MatchScore,
                SkillsToAdd = JsonSerializer.Deserialize<List<string>>(entity.SkillsToAdd) ?? new(),
                SearchKeywords = entity.SearchKeywords,
                CreatedAt = entity.CreatedAt
            };
        }

        #endregion
    }
}
