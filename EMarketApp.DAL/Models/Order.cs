using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMarketApp.DAL.Models
{
    public class Order : BaseEntity
    {
        public string OrderNumber { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int? EmployeeId { get; set; } = null;
        public Employee? Employee { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal Total { get; set; } = 0m;
        public string PaymentMethod { get; set; } = string.Empty;

        public List<OrderDetail> Items { get; set; } = new List<OrderDetail>();
    }
}
