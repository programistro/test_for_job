namespace WebApp.Inputs;

public class DepositInput
{
    public int AccountId { get; set; }
    public decimal Amount { get; set; }

    public Guid? RequestId { get; set; }
}