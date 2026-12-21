using Microsoft.Extensions.DependencyInjection;
using PeerMock.DAL;
using PeerMock.BLL.Interfaces;
using PeerMock.BLL.Services;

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

            return services;
        }
    }
}