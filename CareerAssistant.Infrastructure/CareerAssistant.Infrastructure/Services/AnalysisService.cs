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
    public class AnalysisService : IAnalysisService
    {
        #region Dependencies

        private readonly IResumeRepository _resumeRepository;
        private readonly IAnalysisResultRepository _analysisResultRepository;
        private readonly IAiService _aiService;
        private readonly ILogger<AnalysisService> _logger;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="AnalysisService"/> class.
        /// </summary>
        /// <param name="resumeRepository">The repository used to retrieve resumes.</param>
        /// <param name="analysisResultRepository">The repository used to store analysis results.</param>
        /// <param name="aiService">The service used to analyze resume content.</param>
        /// <param name="logger">The logger used to record analysis activity and errors.</param>
        public AnalysisService(IResumeRepository resumeRepository,
                               IAnalysisResultRepository analysisResultRepository,
                               IAiService aiService,
                               ILogger<AnalysisService> logger)
        {
            _resumeRepository = resumeRepository;
            _analysisResultRepository = analysisResultRepository;
            _aiService = aiService;
            _logger = logger;
        }

        #endregion

        #region Resume Analysis

        /// <summary>
        /// Analyzes a resume and stores the generated analysis result.
        /// </summary>
        /// <param name="resumeId">The identifier of the resume to analyze.</param>
        /// <returns>The analysis result, or <see langword="null"/> if the resume is not found.</returns>
        public async Task<AnalysisResultDto?> AnalyzeAsync(int resumeId)
        {
            // Retrieve the resume before sending its content to the AI service.
            var resume = await _resumeRepository.GetByIdAsync(resumeId);
            if (resume == null)
            {
                _logger.LogWarning("Resume {ResumeId} not found for analysis", resumeId);
                return null;
            }

            // Build the analysis prompt and request an AI-generated response.
            var prompt = BuildPrompt(resume.ExtractedText);
            _logger.LogInformation("Analyzing resume {ResumeId}", resumeId);

            var aiText = await _aiService.GenerateAsync(prompt);

            // Deserialize the AI response into the expected analysis model.
            AiAnalysisResponse? parsed;
            try
            {
                parsed = JsonSerializer.Deserialize<AiAnalysisResponse>(aiText, JsonOptions);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "AI returned invalid JSON for resume {ResumeId}", resumeId);
                throw new InvalidOperationException("The AI returned an answer we could not read. Please try again.");
            }

            if (parsed == null)
                throw new InvalidOperationException("The AI returned an empty answer. Please try again.");

            // Persist the generated analysis result.
            AnalysisResult analysisResult = new()
            {
                ResumeId = resumeId,
                Summary = parsed.Summary,
                Skills = JsonSerializer.Serialize(parsed.Skills),
                Suggestions = JsonSerializer.Serialize(parsed.Suggestions)
            };

            await _analysisResultRepository.AddAsync(analysisResult);
            await _analysisResultRepository.SaveChangesAsync();

            return MapToDto(analysisResult);
        }

        /// <summary>
        /// Retrieves all analysis results associated with a specific resume.
        /// </summary>
        /// <param name="resumeId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<AnalysisResultDto>> GetByResumeIdAsync(int resumeId)
        {
            var items = await _analysisResultRepository.GetByResumeIdAsync(resumeId);
            return items.Select(MapToDto);
        }


        private static AnalysisResultDto MapToDto(AnalysisResult entity)
        {
            return new AnalysisResultDto
            {
                Id = entity.Id,
                ResumeId = entity.ResumeId,
                Summary = entity.Summary,
                Skills = JsonSerializer.Deserialize<List<string>>(entity.Skills) ?? new(),
                Suggestions = JsonSerializer.Deserialize<List<string>>(entity.Suggestions) ?? new(),
                CreatedAt = entity.CreatedAt
            };
        }


        /// <summary>
        /// Builds the prompt that instructs the AI service to analyze the resume and return structured JSON.
        /// </summary>
        /// <param name="resumeText">The extracted text from the resume.</param>
        /// <returns>A formatted prompt containing the analysis instructions and resume text.</returns>
        private static string BuildPrompt(string resumeText)
        {
            return $$"""
                You are an expert career coach and resume reviewer.
                Read the resume below and reply with JSON only, in exactly this shape:
                {
                  "summary": "a clean summary of the candidate in 3 to 4 sentences",
                  "skills": ["skill one", "skill two"],
                  "suggestions": ["one clear improvement", "another clear improvement"]
                }

                Rules:
                - List technical skills and tools that appear in the resume.
                - Give 5 to 8 specific, practical suggestions.
                - Do not invent experience that is not in the resume.

                Resume:
                {{resumeText}}
                """;
        }

        #endregion
    }
}
