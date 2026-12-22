using CareerAssistant.Core.Entities;
using CareerAssistant.Core.IRepositories;
using CareerAssistant.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Infrastructure.Repositories
{
    public class JobRecommendationRepository : GeneralRepository<JobRecommendation>, IJobRecommendationRepository
    {
        private readonly AppDbContext _appDbContext;
        public JobRecommendationRepository(AppDbContext appDbContext) : base(appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<JobRecommendation>> GetByResumeIdAsync(int resumeId)
        {
            return await _appDbContext.JobRecommendations
                .Where(j => j.ResumeId == resumeId && !j.IsDeleted)
                .OrderByDescending(j => j.CreatedAt)
                .ThenByDescending(j => j.MatchScore)
                .ToListAsync();
        }
    }
}
