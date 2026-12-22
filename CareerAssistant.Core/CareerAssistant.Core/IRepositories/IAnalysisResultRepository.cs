using CareerAssistant.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.IRepositories
{
    public interface IAnalysisResultRepository : IGeneralRepository<AnalysisResult>
    {
        Task<IEnumerable<AnalysisResult>> GetByResumeIdAsync(int resumeId);
    }
}
