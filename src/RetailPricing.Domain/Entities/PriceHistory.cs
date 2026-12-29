namespace RetailPricing.Domain.Entities;

public class PriceHistory
{
    public Guid Id { get; private set; }
    public Guid StorePriceId { get; private set; }
    public decimal? OldPrice { get; private set; }
    public decimal NewPrice { get; private set; }
    public DateTime ChangedAt { get; private set; }
    public String ChangedBy { get; private set; } 

    public PriceHistory(Guid storePriceId, decimal? oldPrice, decimal newPrice, String changedBy)
    {
        if(storePriceId == Guid.Empty)
        {
            throw new ArgumentException("StorePriceId is required", nameof(storePriceId));
        }
        if(oldPrice <= 0)
        {
            throw new ArgumentException("Old price cannot be negative or zero", nameof(oldPrice));
        }
        if(newPrice <= 0)
        {
            throw new ArgumentException("New price cannot be negative or zero", nameof(newPrice));
        }
        if(oldPrice == newPrice)
        {
            throw new ArgumentException("Old price and new price cannot be the same", nameof(newPrice));
        }
        if(string.IsNullOrWhiteSpace(changedBy))
        {
            throw new ArgumentException("ChangedBy is required", nameof(changedBy));
        }
        Id = Guid.NewGuid();
        StorePriceId = storePriceId;
        OldPrice = oldPrice;
        NewPrice = newPrice;
        ChangedAt = DateTime.UtcNow;
        ChangedBy = changedBy.Trim();
    }

    private PriceHistory()
    {
        NewPrice = 0;
        ChangedBy = string.Empty;
    }
}