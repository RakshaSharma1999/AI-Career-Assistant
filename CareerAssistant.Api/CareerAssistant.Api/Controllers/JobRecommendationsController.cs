using CareerAssistant.Core.DTOs;
using CareerAssistant.Core.IRepositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CareerAssistant.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobRecommendationsController : ControllerBase
    {
        #region Dependencies

        private readonly IJobRecommendationService _jobService;
        private readonly ILogger<JobRecommendationsController> _logger;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="JobRecommendationsController"/> class.
        /// </summary>
        /// <param name="jobService">The service used to generate and retrieve job recommendations.</param>
        /// <param name="logger">The logger used to record controller activity and errors.</param>
        public JobRecommendationsController(IJobRecommendationService jobService,
                                            ILogger<JobRecommendationsController> logger)
        {
            _jobService = jobService;
            _logger = logger;
        }

        #endregion

        #region Job Recommendation Generation

        /// <summary>
        /// Generates job recommendations for a resume.
        /// </summary>
        /// <param name="resumeId">The identifier of the resume.</param>
        /// <returns>The generated recommendations, or an appropriate HTTP error response.</returns>
        [HttpPost("{resumeId}")]
        public async Task<IActionResult> JobRecommend(int resumeId)
        {
            try
            {
                // Request job recommendations from the application service.
                var result = await _jobService.RecommendAsync(resumeId);
                if (result == null)
                {
                    _logger.LogWarning($"Resume with ID {resumeId} not found.");    
                    return NotFound(ApiResponse<IEnumerable<JobRecommendationDto>>.Fail($"Resume with ID {resumeId} not found."));
                }
                return Ok(ApiResponse<IEnumerable<JobRecommendationDto>>.Ok(result, "Job recommendations generated successfully."));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, $"Resume with ID {resumeId} not found.");
                return StatusCode(StatusCodes.Status502BadGateway, ApiResponse<IEnumerable<JobRecommendationDto>>.Fail($"Error generating job recommendations: {ex.Message}"));
            }
        }

        #endregion

        #region Job Recommendation Retrieval

        /// <summary>
        /// Retrieves stored job recommendations for a resume.
        /// </summary>
        /// <param name="resumeId">The identifier of the resume.</param>
        /// <returns>The stored recommendations, or an appropriate HTTP error response.</returns>
        [HttpGet("resume/{resumeId}")]
        public async Task<IActionResult> GetByResumeId(int resumeId)
        {
            // Retrieve previously generated recommendations for the resume.
            var jobrecommendations = await _jobService.GetByResumeIdAsync(resumeId);
            if(jobrecommendations ==null || !jobrecommendations.Any())
            {
                _logger.LogWarning($"No job recommendations found for resume ID {resumeId}.");
                return NotFound(ApiResponse<IEnumerable<JobRecommendationDto>>.Fail($"No job recommendations found for resume ID {resumeId}."));
            }
            return Ok(ApiResponse<IEnumerable<JobRecommendationDto>>.Ok(jobrecommendations, "Job recommendations retrieved successfully."));
        }

        #endregion
    }
}
