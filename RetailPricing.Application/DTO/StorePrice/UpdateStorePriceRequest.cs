using System;
using System.Collections.Generic;
using System.Text;

namespace RetailPricing.Application.DTO.StorePrice
{
    public class UpdateStorePriceRequest
    {
        public Guid StorePriceId { get; set; }
        public decimal Price { get; set; } = decimal.Zero;
        public byte[] RowVersion { get; set; } = [];
    }
}
