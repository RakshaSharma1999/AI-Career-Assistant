using CareerAssistant.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.IRepositories
{
    public interface IJobRecommendationRepository : IGeneralRepository<JobRecommendation>
    {
        Task<IEnumerable<JobRecommendation>> GetByResumeIdAsync(int resumeId);
    }
}
