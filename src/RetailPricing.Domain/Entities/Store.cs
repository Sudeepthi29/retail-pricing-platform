namespace RetailPricing.Domain.Entities;

public class Store
{
    public Guid Id { get; private set; }
    public string StoreCode { get; private set; } 
    public string Name { get; private set; }
    public string? Address { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public byte[] RowVersion { get; private set; } = [];

    public Store(string storeCode, string name, string address)
    {
        if (string.IsNullOrWhiteSpace(storeCode))
        {
            throw new ArgumentException("Store code is required", nameof(storeCode));
        }
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required", nameof(name));
        }

        

        Id = Guid.NewGuid();
        StoreCode = storeCode.Trim();
        Name = name.Trim();
        if (Address != null)
            Address = address.Trim();
        CreatedAt = DateTime.UtcNow;
        IsActive = true;
    }

    private Store()
    {
        StoreCode = string.Empty;
        Address = string.Empty;
        Name = string.Empty;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required", nameof(name));
        }

        Name = name.Trim();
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