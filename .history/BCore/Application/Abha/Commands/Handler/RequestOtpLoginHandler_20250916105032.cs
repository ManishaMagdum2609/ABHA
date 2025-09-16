using Backend.Core.Application.Abha.Commands;
using Backend.Core.Application.DTOs;
using Backend.Core.Application.Interfaces;

namespace Backend.Core.Application.Abha.Commands.Handler
{
    public class RequestOtpLoginHandler
    {
        private readonly IAbhaLoginService _service;

        public RequestOtpLoginHandler(IAbhaLoginService service)
        {
            _service = service;
        }

        public async Task<OtpResponse> Handle(RequestOtpLoginCommand command)
        {
            return await _service.RequestOtpLoginAsync(command.Index, command.TxnId);
        }
    }
}
