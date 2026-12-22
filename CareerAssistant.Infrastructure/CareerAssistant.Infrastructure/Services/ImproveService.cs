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

namespace CareerAssistant.Infrastructure.Services;

/// <summary>
/// Provides services for improving resumes, retrieving improved versions, and generating PDF files.
/// </summary>
public class ImproveService : IImproveService
{
    #region Dependencies

    private readonly IPdfGenerator _pdfGenerator;
    private readonly IImprovedResumeRepository _improvedResumeRepository;
    private readonly IAiService _aiService;
    private readonly IResumeRepository _resumeRepository;
    private readonly ILogger<ImproveService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="ImproveService"/> class.
    /// </summary>
    /// <param name="pdfGenerator">The service used to generate resume PDF files.</param>
    /// <param name="improvedResumeRepository">The repository used to store and retrieve improved resumes.</param>
    /// <param name="aiService">The service used to improve resume content.</param>
    /// <param name="resumeRepository">The repository used to retrieve original resumes.</param>
    /// <param name="logger">The logger used to record service activity and errors.</param>
    public ImproveService(IPdfGenerator pdfGenerator, 
                          IImprovedResumeRepository improvedResumeRepository,
                          IAiService aiService,
                          IResumeRepository resumeRepository,
                          ILogger<ImproveService> logger)
    {
        _pdfGenerator = pdfGenerator;
        _improvedResumeRepository = improvedResumeRepository;
        _aiService = aiService;
        _resumeRepository = resumeRepository;
        _logger = logger;
    }

    #endregion

    #region Resume Improvement

    /// <summary>
    /// Improves a resume using the configured AI service and saves the result.
    /// </summary>
    /// <param name="resumeId">The identifier of the resume to improve.</param>
    /// <returns>The improved resume, or <see langword="null"/> if the resume is not found.</returns>
    public async Task<ImprovedResumeDto?> ImproveAsync(int resumeId)
    {
        // Retrieve the original resume before requesting an AI improvement.
        var resume = await _resumeRepository.GetByIdAsync(resumeId);
        if (resume == null)
        {
            _logger.LogWarning("Resume {ResumeId} not found for improvement", resumeId);
            return null;
        }
        _logger.LogInformation("Improving resume {ResumeId}", resumeId);

        // Generate and deserialize the AI improvement response.
        var aiText = await _aiService.GenerateAsync(BuildPrompt(resume.ExtractedText));
        AiImproveResponse? parsed;
        try
        {
            parsed = JsonSerializer.Deserialize<AiImproveResponse>(aiText, JsonOptions);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "AI returned invalid JSON while improving resume {ResumeId}", resumeId);
            throw new InvalidOperationException("The AI returned an answer we could not read. Please try again.");
        }

        if(parsed ==null || string.IsNullOrWhiteSpace(parsed.ImprovedText))
        {
            _logger.LogError("AI returned empty improved text for resume {ResumeId}", resumeId);
            throw new InvalidOperationException("The AI returned an empty answer. Please try again.");
        }

        // Store the improved resume and its change summary.
        ImprovedResume improvedResume = new()
        {
            ResumeId = resumeId,
            ImprovedText = parsed.ImprovedText,
            ChangesSummary = JsonSerializer.Serialize(parsed.ChangesSummary)
        };
        await _improvedResumeRepository.AddAsync(improvedResume);
        await _improvedResumeRepository.SaveChangesAsync();

        _logger.LogInformation("Improved resume {ImprovedId} saved for resume {ResumeId}", improvedResume.Id, resumeId);

        return MapToDto(improvedResume);
    }

    #endregion

    #region Improved Resume Retrieval

    /// <summary>
    /// Retrieves all improved versions associated with a resume.
    /// </summary>
    /// <param name="resumeId">The identifier of the original resume.</param>
    /// <returns>The improved resume versions associated with the resume.</returns>
    public async Task<IEnumerable<ImprovedResumeDto>> GetByResumeIdAsync(int resumeId)
    {
        var items = await _improvedResumeRepository.GetByResumeIdAsync(resumeId);
        return items.Select(MapToDto);
    }

    #endregion

    #region PDF Generation

    /// <summary>
    /// Generates a PDF file for an improved resume.
    /// </summary>
    /// <param name="improvedResumeId">The identifier of the improved resume.</param>
    /// <returns>The PDF content and file name, or <see langword="null"/> if the resume is not found.</returns>
    public async Task<(byte[] Content, string FileName)?> GetPdfAsync(int improvedResumeId)
    {
        // Retrieve the improved resume before generating its PDF file.
        var improved = await _improvedResumeRepository.GetByIdAsync(improvedResumeId);
        if(improved == null)
        {
            _logger.LogWarning("Improved resume {ImprovedId} not found for PDF generation", improvedResumeId);
            return null;
        }

        var pdf = _pdfGenerator.GenerateResumePdf("Improved Resume", improved.ImprovedText);
        return (pdf, $"improved-resume-{improved.Id}.pdf");
    }

    #endregion

    #region Result Mapping

    /// <summary>
    /// Converts an improved resume entity to its DTO representation.
    /// </summary>
    /// <param name="entity">The improved resume entity.</param>
    /// <returns>The mapped improved resume DTO.</returns>
    private static ImprovedResumeDto MapToDto(ImprovedResume entity)
    {
        return new ImprovedResumeDto
        {
            Id = entity.Id,
            ResumeId = entity.ResumeId,
            ImprovedText = entity.ImprovedText,
            ChangesSummary = JsonSerializer.Deserialize<List<string>>(entity.ChangesSummary) ?? new(),
            CreatedAt = entity.CreatedAt
        };
    }

    #endregion

    #region Prompt Building

    /// <summary>
    /// Builds the prompt used to request an improved resume from the AI service.
    /// </summary>
    /// <param name="resumeText">The extracted text of the original resume.</param>
    /// <returns>A formatted prompt containing the improvement instructions and resume text.</returns>
    private static string BuildPrompt(string resumeText)
    {
        return $$"""
                You are an expert resume writer.
                Rewrite the resume below to make it stronger and ready to send to employers.
                Reply with JSON only, in exactly this shape:
                {
                  "improvedText": "the full improved resume as plain text, with clear section headings and one line per bullet",
                  "changesSummary": ["short note on one change you made", "another change"]
                }

                Rules:
                - Use only facts that appear in the original resume.
                - Never invent jobs, projects, skills, numbers or dates.
                - Improve the summary, fix grammar, and start bullet points with strong action verbs.
                - Keep the same sections, in a clean and consistent order.
                - Do not use markdown symbols such as asterisks or hash signs.
                - If an important skill is missing, do not add it. Mention it in changesSummary instead.

                Original resume:
                {{resumeText}}
                """;
    }

    #endregion
}
