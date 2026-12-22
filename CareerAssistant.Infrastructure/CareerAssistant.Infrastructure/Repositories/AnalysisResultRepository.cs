using CareerAssistant.Core.Entities;
using CareerAssistant.Core.IRepositories;
using CareerAssistant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Infrastructure.Repositories;

/// <summary>
/// Provides data access operations for resume analysis results.
/// </summary>
public class AnalysisResultRepository : GeneralRepository<AnalysisResult>, IAnalysisResultRepository
{
    #region Dependencies

    private readonly AppDbContext _appDbContext;
    private readonly ILogger<AnalysisResultRepository> _logger;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="AnalysisResultRepository"/> class.
    /// </summary>
    /// <param name="appDbContext">The database context used to access analysis results.</param>
    /// <param name="logger">The logger used to record repository activity and errors.</param>
    public AnalysisResultRepository(AppDbContext appDbContext,
                                    ILogger<AnalysisResultRepository> logger) :
                                    base(appDbContext)
    {
        _appDbContext = appDbContext;
        _logger = logger;
    }

    #endregion

    #region Analysis Result Queries

    /// <summary>
    /// Retrieves non-deleted analysis results for a resume, ordered by creation date descending.
    /// </summary>
    /// <param name="resumeId">The identifier of the resume.</param>
    /// <returns>The analysis results associated with the specified resume.</returns>
    public async Task<IEnumerable<AnalysisResult>> GetByResumeIdAsync(int resumeId)
    {
        try
        {
            _logger.LogInformation($"Retrieving analysis results for ResumeId: {resumeId}");
            return await _appDbContext.AnalysisResults.Where(p => p.ResumeId == resumeId
                                                            && !p.IsDeleted)
                                                             .OrderByDescending(p => p.CreatedAt)
                                                             .ToListAsync();
        }
        catch (Exception ex) 
        {
         _logger.LogError(ex, $"An error occurred while retrieving analysis results for ResumeId: {resumeId}");
           return Enumerable.Empty<AnalysisResult>();
        }
    }

    #endregion
}