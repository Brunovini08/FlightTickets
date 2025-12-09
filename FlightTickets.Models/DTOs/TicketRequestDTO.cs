using MongoDB.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightTickets.Models.DTOs
{
    public class TicketRequestDTO
    {
        public string PassengerName { get; init; }
        public string FlightNumber { get; init; }
        public string SeatNumber { get; init; }
        public decimal Price { get; init; }
    }
}
