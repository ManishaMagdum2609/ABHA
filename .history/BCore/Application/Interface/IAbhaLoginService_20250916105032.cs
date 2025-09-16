using Backend.Core.Application.DTOs;
using Backend.Core.Domain.Model;

namespace Backend.Core.Application.Interfaces
{
    public interface IAbhaLoginService
    {
        Task<List<AbhaAccount>> SearchAbhaAsync(string mobile);
        Task<OtpResponse> RequestOtpLoginAsync(int index, string txnId);
        Task<VerifyOtpResponse> VerifyAbhaLoginAsync(string txnId, string otp);
    }
}
