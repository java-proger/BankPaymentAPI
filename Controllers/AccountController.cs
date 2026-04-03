using BankPaymentAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankPaymentAPI.Controllers
{
    [ApiController]
    [Route("api/account")]
    [Authorize]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet("balance/{currencyCode}")]
        public async Task<IActionResult> GetBalance(string currencyCode)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);

            var balance = await _accountService.GetBalance(userId, currencyCode);

            return Ok(balance);
        }
    }
}