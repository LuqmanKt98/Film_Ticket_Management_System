using FilmTicketApp.Models;

namespace FilmTicketApp.Data.Services
{
    public class PriceNotificationService : IPriceNotificationService
    {
        public PriceNotificationService()
        {
        }

        public async Task NotifyPriceUpdateAsync(List<TicketType> updatedTicketTypes)
        {
            // Price notification service without SignalR
            // This method can be extended to implement other notification mechanisms
            // such as email notifications, logging, etc.
            await Task.CompletedTask;
        }

        public async Task NotifyPriceUpdateAsync(TicketType updatedTicketType)
        {
            await NotifyPriceUpdateAsync(new List<TicketType> { updatedTicketType });
        }
    }
}