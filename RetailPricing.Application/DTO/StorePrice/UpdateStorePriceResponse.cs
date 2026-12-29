using System;
using System.Collections.Generic;
using System.Text;

namespace RetailPricing.Application.DTO.StorePrice
{
    public class UpdateStorePriceResponse
    {
        public string StoreCode { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal Price { get; set; } = decimal.Zero;
        public byte[] RowVersion { get; set; } = [];
    }
}
