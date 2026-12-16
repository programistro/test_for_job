namespace WebApp.Inputs;

public class TransferInput
{
    public int AccountFromId { get; set; }
    public int AccountToId { get; set; }
    public decimal Amount { get; set; }

    public Guid? RequestId { get; set; }
}