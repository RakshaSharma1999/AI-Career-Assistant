using CareerAssistant.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.IServices
{
    public interface IImproveService
    {
        Task<ImprovedResumeDto?> ImproveAsync(int resumeId);
        Task<IEnumerable<ImprovedResumeDto>> GetByResumeIdAsync(int resumeId);
        Task<(byte[] Content, string FileName)?> GetPdfAsync(int improvedResumeId);
    }
}
