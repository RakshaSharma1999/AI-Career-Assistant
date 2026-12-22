using CareerAssistant.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.IServices
{
    public interface IAnalysisService
    {
        Task<AnalysisResultDto?> AnalyzeAsync(int resumeId);
        Task<IEnumerable<AnalysisResultDto>> GetByResumeIdAsync(int resumeId);
    }
}
