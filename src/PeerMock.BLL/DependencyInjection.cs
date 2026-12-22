using Microsoft.Extensions.DependencyInjection;
using PeerMock.DAL;
using PeerMock.BLL.Interfaces;
using PeerMock.BLL.Services;

using Microsoft.AspNetCore.Identity;
using PeerMock.DAL.Models;

namespace PeerMock.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDataAccess(connectionString);

            services.AddScoped<IWalletService, WalletService>();
            services.AddScoped<IRewardWriter, RewardWriter>();

            services.AddAutoMapper(
                cfg => { },
                typeof(DependencyInjection).Assembly);

            services.AddScoped<IJobService, JobService>();
            services.AddScoped<IJobApplicationService, JobApplicationService>();
            services.AddScoped<IInterviewSlotService, InterviewSlotService>();
            services.AddScoped<IInterviewBookingService, InterviewBookingService>();    

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICompanyService, CompanyService>();

            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

            services.AddScoped<IAssessmentService, AssessmentService>();

            return services;
        }
    }
}
