using Backend.Web.Controllers;
using Microsoft.AspNetCore.Http;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Backend.Core.Interface
{
    public interface IAbhaLogin_Service
    {
        Task<List<AbhaAccount>> SearchAbhaAsync(string mobile);
        Task<OtpResponse> RequestOtpLoginAsync(int index, string txnId);
        Task<VerifyOtpResponse> VerifyAbhaLoginAsync(string txnId, string otp);
    }


    public class AbhaEntry
    {
        public int index { get; set; }
        public string ABHANumber { get; set; }
        public string name { get; set; }
    }

    public class AbhaAccount
    {
        public string txnId { get; set; }
        public List<AbhaEntry> ABHA { get; set; } = new List<AbhaEntry>();
    }

    public class OtpResponse
    {
        public string txnId { get; set; }
    }

    public class AbhaAccountDto
    {
        public string ABHANumber { get; set; }
        public string PreferredAbhaAddress { get; set; }
        public string Name { get; set; }
    }

    public class VerifyOtpResponse
    {
        public string TxnId { get; set; }
        public List<AbhaAccountDto> Accounts { get; set; }
    }
}

