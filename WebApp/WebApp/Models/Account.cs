namespace WebApp.Models;

public class Account
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Currency { get; set; } = null!;

    public User User { get; set; } = null!;

    public ICollection<Transaction> Outgoing { get; set; } = new List<Transaction>();

    public ICollection<Transaction> Incoming { get; set; } = new List<Transaction>();
}
