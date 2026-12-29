using System.ComponentModel.DataAnnotations;

namespace RetailPricing.Application.DTO.StorePrice
{
    public class CreateStorePriceRequest
    {
        [Required(ErrorMessage="StoreCode is Required")]
        [MaxLength(100,ErrorMessage="StoreCode should not exceed 100 characters")]
        public String StoreCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "SKU is Required")]
        [MaxLength(100, ErrorMessage = "SKU should not exceed 100 characters")]
        public String SKU { get; set; } = String.Empty;
        [Required(ErrorMessage ="Price is Required")]
        [Range(
        typeof(decimal),
        "0.01",
        "9999999999999999.99",
        ErrorMessage = "Price must be greater than zero")]
        public decimal Price { get; set; } = decimal.Zero;
        public string ChangedBy { get; set; } = "System";

    }
}
