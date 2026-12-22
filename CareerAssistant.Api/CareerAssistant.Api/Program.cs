
using CareerAssistant.Core.IRepositories;
using CareerAssistant.Core.IServices;
using CareerAssistant.Core.Settings;
using CareerAssistant.Infrastructure.Data;
using CareerAssistant.Infrastructure.Repositories;
using CareerAssistant.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace CareerAssistant.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            string? dbConnection = builder.Configuration.GetConnectionString("DBConnection");
            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(dbConnection));
            builder.Services.AddScoped<IResumeTextExtractor, PdfResumeTextExtractor>();
            builder.Services.AddScoped<IResumeRepository, ResumeRepository>();
            builder.Services.AddScoped<IResumeService, ResumeService>();
            builder.Services.Configure<GeminiSettings>(builder.Configuration.GetSection("Gemini"));
            builder.Services.AddHttpClient<IAiService, GeminiService>();
            builder.Services.AddScoped<IAnalysisService, AnalysisService>();
            builder.Services.AddScoped<IAnalysisResultRepository, AnalysisResultRepository>();
            builder.Services.AddScoped<IImprovedResumeRepository, ImprovedResumeRepository>();
            builder.Services.AddScoped<IPdfGenerator, PdfGenerator>();
            builder.Services.AddScoped<IImproveService, ImproveService>();
            builder.Services.AddScoped<IJobRecommendationRepository, JobRecommendationRepository>();
            builder.Services.AddScoped<IJobRecommendationService, JobRecommendationService>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
