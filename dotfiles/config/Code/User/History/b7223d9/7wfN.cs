public class Transaction
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
}
