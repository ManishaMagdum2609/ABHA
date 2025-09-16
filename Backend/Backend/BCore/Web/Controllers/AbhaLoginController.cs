using Backend.Core.Application.Abha.Commands;
using Backend.Core.Application.Abha.Commands.Handler;
using Backend.Core.Application.Abha.Queries;
using Backend.Core.Application.Abha.Queries.Handler;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AbhaLoginController : ControllerBase
    {
        private readonly SearchAbhaHandler _searchHandler;
        private readonly RequestOtpLoginHandler _otpHandler;
        private readonly VerifyOtpHandler _verifyHandler;

        public AbhaLoginController(
            SearchAbhaHandler searchHandler,
            RequestOtpLoginHandler otpHandler,
            VerifyOtpHandler verifyHandler)
        {
            _searchHandler = searchHandler;
            _otpHandler = otpHandler;
            _verifyHandler = verifyHandler;
        }

        [HttpPost("search-abha")]
        public async Task<IActionResult> SearchAbha([FromBody] SearchAbhaQuery query)
        {
            var result = await _searchHandler.Handle(query);
            return Ok(result);
        }

        [HttpPost("request-otp-login")]
        public async Task<IActionResult> RequestOtpLogin([FromBody] RequestOtpLoginCommand command)
        {
            var result = await _otpHandler.Handle(command);
            return Ok(result);
        }

        [HttpPost("verify-abha-login")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpCommand command)
        {
            var result = await _verifyHandler.Handle(command);
            return Ok(result);
        }
    }
}
