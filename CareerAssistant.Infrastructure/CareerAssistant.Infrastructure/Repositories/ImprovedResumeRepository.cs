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
    public class ImprovedResumeRepository : GeneralRepository<ImprovedResume>, IImprovedResumeRepository
    {
        private readonly AppDbContext _appDbContext;
        public ImprovedResumeRepository(AppDbContext appDbContext) : base(appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<ImprovedResume>> GetByResumeIdAsync(int resumeId)
        {
            return await _appDbContext.ImprovedResumes
                .Where(i => i.ResumeId == resumeId && !i.IsDeleted)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        
    }
}
