using System;
using System.Collections.Generic;
using System.Text;

namespace RetailPricing.Application.DTO.Store
{
    public class StoreResponse
    {
        public Guid Id { get; set; }
        public string StoreCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public bool IsActive { get;  set; }
        public DateTime CreatedAt { get; set; }
    }
}
