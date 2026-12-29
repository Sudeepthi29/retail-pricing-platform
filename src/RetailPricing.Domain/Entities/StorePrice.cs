namespace RetailPricing.Domain.Entities;

public class StorePrice
{
    public Guid Id {get; private set;}
    public Guid StoreId {get; private set;}
    public Guid ProductId {get; private set;}
    public decimal Price {get; private set;}
    public DateTime CreatedAt {get; private set;}
    public DateTime? UpdatedAt {get; private set;}
    public byte[] RowVersion {get; private set;} = Array.Empty<byte>();
    public StorePrice(Guid storeId, Guid productId, decimal price)
    {
        if(price <= 0)
        {
            throw new ArgumentException("Price cannot be negative or zero", nameof(price));
        }
        if(storeId == Guid.Empty)
        {
            throw new ArgumentException("StoreId is required", nameof(storeId));
        }
        if(productId == Guid.Empty)
        {
            throw new ArgumentException("ProductId is required", nameof(productId));
        }
        Id = Guid.NewGuid();
        StoreId = storeId;
        ProductId = productId;
        Price = price;
        CreatedAt = DateTime.UtcNow;
    }
    private StorePrice()
    {
        
    }

    public static (StorePrice Price, PriceHistory History) Create(
    Guid storeId,
    Guid productId,
    decimal price,
    string changedBy)
    {
        var storePrice = new StorePrice(storeId, productId, price);

        var history = new PriceHistory(
            storePrice.Id,
            null,
            price,
            changedBy);

        return (storePrice, history);
    }

    public PriceHistory? ChangePrice(decimal newPrice, string ChangedBy)
    {
        if(newPrice <= 0)
        {
            throw new ArgumentException("Price cannot be negative or zero", nameof(newPrice));
        }
        if(newPrice == Price)
        {
            return null;
        }
        decimal OldPrice = Price;

        var history = new PriceHistory(
            this.Id,
            OldPrice,
            newPrice,
            ChangedBy);

        Price = newPrice;
        UpdatedAt = DateTime.UtcNow;

        return history;
    }
}