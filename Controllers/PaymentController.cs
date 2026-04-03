using BankPaymentAPI.Data;
using BankPaymentAPI.Models;
using BankPaymentAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankPaymentAPI.Controllers
{
    [ApiController]
    [Route("api/payment")]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("transfer")]
        [Authorize]
        public async Task<IActionResult> Transfer(int fromAccountId, int toAccountId, decimal amount)
        {
            await _paymentService.Transfer(fromAccountId, toAccountId, amount);
            return Ok("Transfer successful");
        }
    }
}