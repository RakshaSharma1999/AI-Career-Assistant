using CareerAssistant.Core.DTOs;
using CareerAssistant.Core.Entities;
using CareerAssistant.Core.IRepositories;
using CareerAssistant.Core.IServices;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Infrastructure.Services;

public class ResumeService : IResumeService
{
    private readonly IResumeRepository _resumeRepository;
    private readonly IResumeTextExtractor _resumeTextExtractor;
    private readonly ILogger<ResumeService> _logger;
    public ResumeService(IResumeRepository resumeRepository,
                         IResumeTextExtractor resumeTextExtractor,
                         ILogger<ResumeService> logger)
    {
        _resumeRepository = resumeRepository;
        _resumeTextExtractor = resumeTextExtractor;
        _logger = logger;
    }


    #region UploadAsync

    // Uploads a resume, extracts its text, and saves it to the repository.
    public async Task<ResumeDTO> UploadAsync(string fileName, Stream fileStream)
    {
        var text = _resumeTextExtractor.ExtractText(fileStream);
        if (string.IsNullOrWhiteSpace(text))
        {
            _logger.LogWarning("No text could be read from {FileName}", fileName);
            throw new InvalidOperationException("Could not read any text from this PDF.");
        }

        Resume resume = new Resume
        {
            FileName = fileName,
            ExtractedText = text
        };

        await _resumeRepository.AddAsync(resume);
        await _resumeRepository.SaveChangesAsync();
        _logger.LogInformation("Resume {ResumeId} saved for {FileName}", resume.Id, fileName);
        return MapToDTO(resume);
    }

    #endregion

    #region GetAllAsync

    // Retrieves all resumes from the repository.
    public async Task<IEnumerable<ResumeDTO>> GetAllAsync()
    {
        _logger.LogInformation("Fetching all resumes");
        var resumes = await _resumeRepository.GetAllAsync();
        return resumes.Select(MapToDTO);
    }

    #endregion

    #region GetByIdAsync

    // Retrieves a resume by its identifier.
    public async Task<ResumeDTO?> GetByIdAsync(int id)
    {
        var resume = await _resumeRepository.GetByIdAsync(id);
        if (resume == null)
        {
            _logger.LogWarning("Resume {ResumeId} not found", id);
            return null;
        }
        return MapToDTO(resume);
    }

    #endregion

    #region MapToDTO

    // Maps a resume entity to a resume DTO.
    private static ResumeDTO MapToDTO(Resume resume)
    {
        return new ResumeDTO
        {
            Id = resume.Id,
            FileName = resume.FileName,
            CreatedAt = resume.CreatedAt,
        };
    }

    #endregion
}
