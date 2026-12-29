using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RetailPricing.Application.DTO.Store
{
    public class CreateStoreRequest
    {
        [Required(ErrorMessage = "StoreCode is Required")]
        [StringLength(100,ErrorMessage = "StoreCode doesn't exceed 100 characters")]
        public string StoreCode { get;  set; } = String.Empty;

        [Required(ErrorMessage = "Name is Required")]
        [StringLength(100, ErrorMessage = "Store Name doesn't exceed 100 characters")]
        public string Name { get;  set; } = String.Empty;
        public string? Address { get; set; }
    }
}
