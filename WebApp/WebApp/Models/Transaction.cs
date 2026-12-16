namespace WebApp.Models;

public class Transaction
{
    public int Id { get; set; }

    public int? AccountFromId { get; set; }

    public int? AccountToId { get; set; }

    public decimal Amount { get; set; }

    public TransactionStatus Status { get; set; }
    
    public Guid RequestId { get; set; }

    public int? ParentId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public Account? AccountFrom { get; set; }

    public Account? AccountTo { get; set; }

    public Transaction? Parent { get; set; }

    public ICollection<Transaction> Children { get; set; } = new List<Transaction>();
    
    public static Transaction Deposit(int accountToId, decimal amount, DateTimeOffset now,
        Guid requestId) =>
        new()
        {
            AccountFromId = null,
            AccountToId = accountToId,
            Amount = amount,
            RequestId = requestId,
            Status = TransactionStatus.COMPLETED,
            CreatedAt = now,
        };
}
