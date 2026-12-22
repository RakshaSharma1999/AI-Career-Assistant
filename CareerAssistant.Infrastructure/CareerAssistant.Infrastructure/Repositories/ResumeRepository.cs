using CareerAssistant.Core.Entities;
using CareerAssistant.Core.IRepositories;
using CareerAssistant.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Infrastructure.Repositories
{
    public class ResumeRepository : GeneralRepository<Resume>,IResumeRepository
    {
        public ResumeRepository(AppDbContext appDbContext):base(appDbContext) { }
        
    }
}
