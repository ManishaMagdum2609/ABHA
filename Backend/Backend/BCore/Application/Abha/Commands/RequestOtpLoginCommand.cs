namespace Backend.Core.Application.AbhaLogin.Commands
{
    public class RequestOtpLoginCommand
    {
        public int Index { get; set; }
        public string TxnId { get; set; }
    }
}