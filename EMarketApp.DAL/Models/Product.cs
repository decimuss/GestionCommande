using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMarketApp.DAL.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public string Category { get; set; } = string.Empty;

        public string? Barcode { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
