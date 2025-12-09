using FlightTickets.PaymentAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FlightTickets.PaymentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly ILogger<PaymentController> _logger;
        private readonly IPaymentService _paymentService;
        public PaymentController(ILogger<PaymentController> logger, IPaymentService paymentService)
        {
            _logger = logger;
            _paymentService = paymentService;
        }


        [HttpGet]
        public async Task<IActionResult> ProcessPayment()
        {
            try
            {
                _logger.LogInformation("Processing payment.");
                await _paymentService.GetTicketsFromQueueAsync();
                return Ok("Payment processed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error processing payment: {Message}", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
