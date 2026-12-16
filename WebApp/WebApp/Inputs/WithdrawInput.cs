namespace WebApp.Inputs;

public class WithdrawInput
{
    public int AccountId { get; set; }
    public decimal Amount { get; set; }

    public Guid? RequestId { get; set; }
}