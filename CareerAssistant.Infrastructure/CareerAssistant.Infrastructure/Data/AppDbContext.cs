using CareerAssistant.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CareerAssistant.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Resume> Resumes { get; set; }
        public DbSet<AnalysisResult> AnalysisResults { get; set; }
        public DbSet<ImprovedResume> ImprovedResumes { get; set; }
        public DbSet<JobRecommendation> JobRecommendations { get; set; }
    }
}
