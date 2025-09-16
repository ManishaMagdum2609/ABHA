namespace Backend.Core.Application.AbhaLogin.Commands
{
    public class VerifyOtpCommand
    {
        public string TxnId { get; set; }
        public string Otp { get; set; }
    }
}