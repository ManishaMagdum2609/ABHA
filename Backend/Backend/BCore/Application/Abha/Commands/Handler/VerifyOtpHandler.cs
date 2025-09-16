using Backend.Core.Application.Abha.Commands;
using Backend.Core.Application.DTOs;
using Backend.Core.Application.Interfaces;

namespace Backend.Core.Application.Abha.Commands.Handler
{
    public class VerifyOtpHandler
    {
        private readonly IAbhaLoginService _service;

        public VerifyOtpHandler(IAbhaLoginService service)
        {
            _service = service;
        }

        public async Task<VerifyOtpResponse> Handle(VerifyOtpCommand command)
        {
            return await _service.VerifyAbhaLoginAsync(command.TxnId, command.Otp);
        }
    }
}
