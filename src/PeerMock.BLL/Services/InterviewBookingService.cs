using AutoMapper;
using PeerMock.BLL.DTOs.Bookings;
using PeerMock.BLL.Exceptions;
using PeerMock.BLL.Interfaces;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.BLL.Services
{
    public class InterviewBookingService : IInterviewBookingService
    {
        private readonly IInterviewSlotRepository _slots;
        private readonly IJobApplicationRepository _applications;
        private readonly IInterviewBookingRepository _bookings;
        private readonly IMapper _mapper;

        public InterviewBookingService(
            IInterviewSlotRepository slots,
            IJobApplicationRepository applications,
            IInterviewBookingRepository bookings,
            IMapper mapper)
        {
            _slots = slots;
            _applications = applications;
            _bookings = bookings;
            _mapper = mapper;
        }

        public async Task<InterviewBookingDto> CreateAsync(
            Guid candidateId,
            CreateBookingDto dto,
            CancellationToken ct)
        {
            if (dto.SlotId == Guid.Empty)
            {
                throw new InterviewModuleException(
                    InterviewError.Validation,
                    "Slot ID is required.");
            }

            var slot = await _slots.GetByIdAsync(dto.SlotId, ct)
                ?? throw new InterviewModuleException(
                    InterviewError.NotFound,
                    "Interview slot not found.");

            if (slot.StartsAtUtc <= DateTimeOffset.UtcNow)
            {
                throw new InterviewModuleException(
                    InterviewError.Conflict,
                    "Interview slot has already started.");
            }

            if (!await _applications.ExistsAsync(
                slot.JobId, candidateId, ct))
            {
                throw new InterviewModuleException(
                    InterviewError.Conflict,
                    "Apply for the job before booking an interview.");
            }

            if (await _bookings.HasNonCancelledBookingAsync(
                slot.Id, ct))
            {
                throw new InterviewModuleException(
                    InterviewError.Conflict,
                    "Interview slot is already booked.");
            }

            var booking = new InterviewBooking
            {
                SlotId = slot.Id,
                CandidateId = candidateId,
                Status = "Booked"
            };

            if (!await _bookings.TryCreateAsync(booking, ct))
            {
                throw new InterviewModuleException(
                    InterviewError.Conflict,
                    "Interview slot could not be booked.");
            }

            return _mapper.Map<InterviewBookingDto>(booking);
        }

        public async Task<InterviewBookingDto> GetByIdAsync(
            Guid bookingId,
            Guid candidateId,
            CancellationToken ct)
        {
            var booking = await FindBookingAsync(
                bookingId, candidateId, ct);

            return _mapper.Map<InterviewBookingDto>(booking);
        }

        public async Task CancelAsync(
            Guid bookingId,
            Guid candidateId,
            CancellationToken ct)
        {
            var booking = await FindBookingAsync(
                bookingId, candidateId, ct);

            if (booking.Status != "Booked")
            {
                throw new InterviewModuleException(
                    InterviewError.Conflict,
                    "Only booked interviews can be cancelled.");
            }

            booking.Status = "Cancelled";

            if (!await _bookings.TryUpdateAsync(booking, ct))
            {
                throw new InterviewModuleException(
                    InterviewError.Conflict,
                    "Booking could not be cancelled.");
            }
        }

        private async Task<InterviewBooking> FindBookingAsync(
            Guid bookingId,
            Guid candidateId,
            CancellationToken ct)
        {
            var booking = await _bookings.GetByIdAsync(
                bookingId, ct)
                ?? throw new InterviewModuleException(
                    InterviewError.NotFound,
                    "Booking not found.");

            if (booking.CandidateId != candidateId)
            {
                throw new InterviewModuleException(
                    InterviewError.Forbidden,
                    "You do not own this booking.");
            }

            return booking;
        }
    }
}