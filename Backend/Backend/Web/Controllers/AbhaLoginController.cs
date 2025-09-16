using Backend.Core.Interface;
using Backend.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using static Backend.Infrastructure.Services.Abhalogin_Service;

namespace Backend.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController] 
    public class AbhaLoginController : ControllerBase
    {
        private readonly IAbhaLogin_Service _abhaService;

        public AbhaLoginController(IAbhaLogin_Service abhaService)
        {
            _abhaService = abhaService;
        }

        [HttpPost("search-abha")]
        public async Task<IActionResult> SearchAbha([FromBody] SearchAbhaRequest request) 
        {
            try
            {
                var accounts = await _abhaService.SearchAbhaAsync(request.Mobile);
                return Ok(accounts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
        [HttpPost("request-otp-login")]
        public async Task<IActionResult> RequestOtpLogin([FromBody] RequestOtpRequest request) 
        {
            try
            {
                var result = await _abhaService.RequestOtpLoginAsync(request.Index, request.TxnId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    
        [HttpPost("verify-abha-login")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
        {
            var result = await _abhaService.VerifyAbhaLoginAsync(request.TxnId, request.Otp);
            return Ok(result);
        }

        public class SearchAbhaRequest { public string Mobile { get; set; } }
        public class RequestOtpRequest { public int Index { get; set; } public string TxnId { get; set; } }
        public class VerifyOtpRequest { public string TxnId { get; set; } public string Otp { get; set; } public string Mobile { get; set; } }
    }
}