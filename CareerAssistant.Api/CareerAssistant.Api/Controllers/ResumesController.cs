using CareerAssistant.Core.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CareerAssistant.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResumesController : ControllerBase
    {
        #region Dependencies

        private readonly IResumeService _resumeService;
        private readonly ILogger<ResumesController> _logger;

        public ResumesController(IResumeService resumeService,
                                 ILogger<ResumesController> logger)
        {
            _resumeService = resumeService;
            _logger = logger;
        }

        #endregion

        #region Upload Resume

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("No file uploaded");
                return BadRequest("Please upload a file.");
            }
            if (Path.GetExtension(file.FileName).ToLower() != ".pdf")
            {
                _logger.LogWarning("Invalid file type uploaded: {FileName}", file.FileName);
                return BadRequest("Only PDF files are allowed.");
            }
            if (file.Length > 5 * 1024 * 1024) // 5MB limit
            {
                _logger.LogWarning("File too large: {FileName}", file.FileName);
                return BadRequest("File size exceeds the 5MB limit.");
            }
            try
            {
                using var stream = file.OpenReadStream();
                var result = await _resumeService.UploadAsync(file.FileName, stream);
                _logger.LogInformation("File uploaded successfully: {FileName}", file.FileName);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Error occurred while uploading file: {FileName}", file.FileName);
                return BadRequest(ex.Message);
            }
        }

        #endregion

        #region Get All Resumes

        [HttpGet("getAllResumes")]
        public async Task<IActionResult> GetAll()
        {
            var resumes = await _resumeService.GetAllAsync();
            if (!resumes.Any())
            {
                _logger.LogInformation("No resumes found");
                return NotFound("No resumes found.");
            }
            _logger.LogInformation("Fetched all resumes successfully");
            return Ok(resumes);
        }

        #endregion

        #region Get Resume By Id

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var resume = await _resumeService.GetByIdAsync(id);
            if (resume == null)
            {
                _logger.LogWarning("Resume not found with ID: {Id}", id);
                return NotFound();
            }
            _logger.LogInformation("Fetched resume with ID: {Id}", id);
            return Ok(resume);
        }

        #endregion
    }
}
