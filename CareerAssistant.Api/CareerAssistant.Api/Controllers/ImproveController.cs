using CareerAssistant.Core.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CareerAssistant.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImproveController : ControllerBase
    {
        private readonly IImproveService _improveService;
        private readonly ILogger<ImproveController> _logger;

        public ImproveController(IImproveService improveService,
                                 ILogger<ImproveController> logger)
        {
            _improveService = improveService;
            _logger = logger;
        }

        [HttpPost("{resumeId}")]
        public async Task<IActionResult> Improve(int resumeId)
        {
            try
            {
                var result = await _improveService.ImproveAsync(resumeId);
                if (result == null)
                {
                    _logger.LogWarning("Resume with ID {ResumeId} not found for improvement.", resumeId);
                    return NotFound("Resume not found.");
                }
                _logger.LogInformation("Successfully improved resume with ID {ResumeId}.", resumeId);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Error improving resume with ID {ResumeId}.", resumeId);
                return StatusCode(502, ex.Message);
            }
        }

        [HttpGet("resume/{resumeId}")]
        public async Task<IActionResult> GetByResume(int resumeId)
        {
            var improvedResumes = await _improveService.GetByResumeIdAsync(resumeId);
            if (improvedResumes == null)
            {
                _logger.LogWarning("Improved resume with ID {ResumeId} not found.", resumeId);
                return NotFound("Improved resume not found.");
            }
            _logger.LogInformation("Successfully retrieved improved resume with ID {ResumeId}.", resumeId);
            return Ok(improvedResumes);
        }

        [HttpGet("{improvedResumeId}/pdf")]
        public async Task<IActionResult> DownloadPdf(int improvedResumeId)
        {
            try
            {
                _logger.LogInformation("Attempting to download PDF for improved resume with ID {ImprovedResumeId}.", improvedResumeId);
                var pdf = await _improveService.GetPdfAsync(improvedResumeId);

                if (pdf == null)
                {
                    _logger.LogWarning("PDF for improved resume with ID {ImprovedResumeId} not found.", improvedResumeId);
                    return NotFound("Improved resume not found.");
                }

                _logger.LogInformation("Successfully generated PDF for improved resume with ID {ImprovedResumeId}.", improvedResumeId);
                return File(pdf.Value.Content, "application/pdf", pdf.Value.FileName);
            }
            catch(Exception ex) {
                _logger.LogError(ex, "Error downloading PDF for improved resume with ID {ImprovedResumeId}.", improvedResumeId);
                return StatusCode(500, "An error occurred while generating the PDF.");
            }
        }
    }
}
