namespace Backend.Core.Domain.Model
{
    public class AbhaAccount
    {
        public string TxnId { get; set; }
        public List<AbhaEntry> ABHA { get; set; } = new();
    }
}
