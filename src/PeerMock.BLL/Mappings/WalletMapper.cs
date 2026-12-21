using AutoMapper;
using PeerMock.BLL.DTOs.Ledger;
using PeerMock.BLL.DTOs.Notifications;
using PeerMock.DAL.Models;

namespace PeerMock.BLL.Mappings
{
    public class WalletMapper : Profile
    {
        public WalletMapper()
        {
            CreateMap<LedgerEntry, LedgerEntryDto>();

            CreateMap<Notification, NotificationDto>();
        }
    }
}
