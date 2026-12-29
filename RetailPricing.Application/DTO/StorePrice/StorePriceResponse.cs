using System;
using System.Collections.Generic;
using System.Text;

namespace RetailPricing.Application.DTO.StorePrice
{
    public class StorePriceResponse
    {
        public Guid Id { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string StoreCode { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt {  get; set; }

        public byte[] RowVersion { get; set; } = [];
    }
}
