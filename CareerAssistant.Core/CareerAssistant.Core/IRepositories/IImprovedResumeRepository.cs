using CareerAssistant.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Core.IRepositories
{
    public interface IImprovedResumeRepository:IGeneralRepository<ImprovedResume>
    {
        Task<IEnumerable<ImprovedResume>> GetByResumeIdAsync(int resumeId);
    }
}
