using CareerAssistant.Core.DTOs;
using CareerAssistant.Core.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CareerAssistant.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AnalysisController : ControllerBase
{
    #region Dependencies

    private readonly IAnalysisService _analysisService;
    private readonly ILogger<AnalysisController> _logger;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="AnalysisController"/> class.
    /// </summary>
    /// <param name="analysisService">The service used to analyze resumes and retrieve results.</param>
    /// <param name="logger">The logger used to record controller activity and errors.</param>
    public AnalysisController(IAnalysisService analysisService,
                              ILogger<AnalysisController> logger)
    {
        _analysisService = analysisService;
        _logger = logger;
    }

    #endregion

    #region Resume Analysis

    /// <summary>
    /// Analyzes a resume and returns the generated analysis result.
    /// </summary>
    /// <param name="resumeId">The identifier of the resume to analyze.</param>
    /// <returns>The analysis result, or an appropriate HTTP error response.</returns>
    [HttpPost("{resumeId}")]
    public async Task<IActionResult> Analyze(int resumeId)
    {
        try
        {
            // Request an analysis from the application service.
            var result = await _analysisService.AnalyzeAsync(resumeId);
            if (result == null)
            {
                _logger.LogWarning("Resume with ID {ResumeId} not found for analysis.", resumeId);
                return NotFound(ApiResponse<AnalysisResultDto>.Fail($"Resume with ID {resumeId} not found."));
            }
            _logger.LogInformation("Successfully analyzed resume with ID {ResumeId}.", resumeId);
            return Ok(ApiResponse<AnalysisResultDto>.Ok(result, "Analysis completed."));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "An error occurred while analyzing the resume with ID {ResumeId}", resumeId);
            return StatusCode(StatusCodes.Status502BadGateway, ApiResponse<AnalysisResultDto>.Fail($"An error occurred while analyzing the resume: {ex.Message}"));
        }
    }

    #endregion

    #region Analysis Result Retrieval

    /// <summary>
    /// Retrieves all analysis results associated with a resume.
    /// </summary>
    /// <param name="resumeId">The identifier of the resume.</param>
    /// <returns>The resume analysis results, or an appropriate HTTP error response.</returns>
    [HttpGet("results/{resumeId}")]
    public async Task<IActionResult> GetByResume(int resumeId)
    {
        try
        {
            // Retrieve previously generated analysis results for the resume.
            var results = await _analysisService.GetByResumeIdAsync(resumeId);
            if (results == null || !results.Any())
            {
                _logger.LogWarning("No analysis results found for resume with ID {ResumeId}.", resumeId);
                return NotFound(ApiResponse<IEnumerable<AnalysisResultDto>>.Fail($"No analysis results found for resume with ID {resumeId}."));
            }
            _logger.LogInformation("Successfully retrieved analysis results for resume with ID {ResumeId}.", resumeId);
            return Ok(ApiResponse<IEnumerable<AnalysisResultDto>>.Ok(results, "Analysis results retrieved successfully."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving analysis results for resume with ID {ResumeId}", resumeId);
            return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse<IEnumerable<AnalysisResultDto>>.Fail($"An error occurred while retrieving analysis results: {ex.Message}"));
        }
    }

    #endregion
}