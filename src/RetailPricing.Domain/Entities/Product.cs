namespace RetailPricing.Domain.Entities{
  public class Product
  {
    public Guid Id { get; private set; } 
    public string SKU { get; private set; } = string.Empty;
    public string Name { get; private set; }=string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } 
    public DateTime CreatedAt { get; private set; } 
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public Product(string sku, string name, string? description = null)
    {
        
        if(string.IsNullOrWhiteSpace(sku))
        {
            throw new ArgumentException("SKU is required", nameof(sku));
        }
        if(string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required", nameof(name));
        }
        Id = Guid.NewGuid();
        SKU = sku.Trim();
        Name = name.Trim();
        Description = description;
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    private Product()
    {
        
    }
    public void UpdateDetails( string name, string? description=null)
    {
        if(string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required", nameof(name));
        }
        Name = name.Trim();
        Description = description;
    }

    public void Activate()
    {
        IsActive = true;
    }
    public void Deactivate()
    {
        IsActive = false;
    }

  }
}