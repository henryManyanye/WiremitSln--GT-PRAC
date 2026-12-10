namespace Wiremit.Models;

public class Transfer
{
    public long customerId { get; set; }
    public long recipientId { get; set; }
    public decimal amount { get; set; }
}
