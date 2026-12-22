using CareerAssistant.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.IServices
{
    public interface IResumeService
    {
        Task<ResumeDTO> UploadAsync(string fileName, Stream fileStream);
        Task<IEnumerable<ResumeDTO>> GetAllAsync();
        Task<ResumeDTO?> GetByIdAsync(int id);
    }
}
