using FlightTickets.Models.DTOs;

namespace FlightTickets.OrderAPI.Services.Interfaces
{
    public interface ITicketService
    {
        public Task<TicketReponseDTO> CreateTicketAsync(TicketRequestDTO ticketRequest);
    }
}
