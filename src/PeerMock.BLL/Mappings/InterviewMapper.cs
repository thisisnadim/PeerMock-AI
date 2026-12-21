using AutoMapper;
using PeerMock.BLL.DTOs.Applications;
using PeerMock.BLL.DTOs.Bookings;
using PeerMock.BLL.DTOs.Jobs;
using PeerMock.BLL.DTOs.Slots;
using PeerMock.DAL.Models;

namespace PeerMock.BLL.Mappings
{
    public class InterviewMapper : Profile
    {
        public InterviewMapper()
        {
            CreateMap<JobPosting, JobDto>();

            CreateMap<JobApplication, JobApplicationDto>();

            CreateMap<InterviewSlot, InterviewSlotDto>();

            CreateMap<InterviewBooking, InterviewBookingDto>();
        }
    }
}