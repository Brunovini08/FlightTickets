using FlightTickets.Models.DTOs;
using FlightTickets.Models.Models;
using FlightTickets.OrderAPI.Services.Interfaces;
using Microsoft.AspNetCore.Connections;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace FlightTickets.OrderAPI.Services
{
    public class TicketService : ITicketService
    {
        public async Task<TicketReponseDTO> CreateTicketAsync(TicketRequestDTO ticketRequest)
        {
            try
            {
                var newTicket = new Ticket
                (
                    ticketRequest.PassengerName,
                    ticketRequest.FlightNumber,
                    ticketRequest.SeatNumber,
                    ticketRequest.Price
                );

                var factory = new ConnectionFactory { HostName = "localhost" };
                using var connection = await factory.CreateConnectionAsync();
                using var channel = await connection.CreateChannelAsync();
                await channel.QueueDeclareAsync(queue: "ticketOrder",
                                     durable: false,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);

                var ticketString = JsonSerializer.Serialize(newTicket);
                var body = Encoding.UTF8.GetBytes(ticketString);

                await channel.BasicPublishAsync(
                                     exchange: string.Empty,
                                     routingKey: "ticketOrder",
                                     body: body);
                var createdTicket = new TicketReponseDTO
                {
                    Id = newTicket.Id.ToString(),
                    PassengerName = newTicket.PassengerName,
                    FlightNumber = newTicket.FlightNumber,
                    SeatNumber = newTicket.SeatNumber,
                    Price = newTicket.Price
                };

                return createdTicket;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating ticket: " + ex.Message);
            }
        }
    }
}
