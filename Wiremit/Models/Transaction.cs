namespace Wiremit.Models;

public class Transaction
{
    public string id { get; set; }
    public long customerId { get; set; }
    public long recipientId { get; set; }
    public decimal amount { get; set; }
    public decimal fee { get; set; }
    public decimal total { get; set; }
    public string status { get; set; }
    public string createdAt { get; set; }
}
