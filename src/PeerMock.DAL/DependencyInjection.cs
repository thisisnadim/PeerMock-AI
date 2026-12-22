using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PeerMock.DAL.Data;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Repositories;

namespace PeerMock.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddHealthChecks()
                .AddDbContextCheck<ApplicationDbContext>();

            services.AddScoped<IWalletRepository, WalletRepository>();

            services.AddScoped<IJobRepository, JobRepository>();
            services.AddScoped<IJobApplicationRepository, JobApplicationRepository>();
            services.AddScoped<IInterviewSlotRepository, InterviewSlotRepository>();
            services.AddScoped<IInterviewBookingRepository, InterviewBookingRepository>(); 

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICompanyRepository, CompanyRepository>();


            services.AddScoped<IAssessmentRepository, AssessmentRepository>();

            return services;
        }
    }
}
