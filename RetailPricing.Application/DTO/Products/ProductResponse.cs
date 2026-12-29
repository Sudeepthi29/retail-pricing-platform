namespace RetailPricing.Application.DTO.Products
{
    public class ProductResponse
    {
        public Guid Id { get; set; }
        public string SKU { get; set; }=string.Empty;
        public string Name { get; set; }=string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } 
    }
}
