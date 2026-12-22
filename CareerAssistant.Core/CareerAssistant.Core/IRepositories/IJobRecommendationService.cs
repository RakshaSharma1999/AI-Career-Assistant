using CareerAssistant.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.IRepositories
{
    public interface IJobRecommendationService
    {
        Task<IEnumerable<JobRecommendationDto>?> RecommendAsync(int resumeId);
        Task<IEnumerable<JobRecommendationDto>> GetByResumeIdAsync(int resumeId);
    }
}
