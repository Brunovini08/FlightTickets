using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FlightTickets.Models.DTOs
{
    public class TicketReponseDTO
    {
        [BsonId]
        public string Id { get;  set; }
        public string PassengerName { get;  set; }
        public string FlightNumber { get;  set; }
        public string SeatNumber { get;  set; }
        public decimal Price { get;  set; }
    }
}
