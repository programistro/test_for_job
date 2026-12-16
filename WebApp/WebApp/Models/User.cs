namespace WebApp.Models;

public class User
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}
