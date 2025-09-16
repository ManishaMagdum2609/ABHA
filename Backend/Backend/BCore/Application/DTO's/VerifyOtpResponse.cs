namespace Backend.Core.Application.DTOs
{
    public class VerifyOtpResponse
    {
        public string TxnId { get; set; }
        public List<AbhaAccountDTO> Accounts { get; set; } = new();
    }
}
