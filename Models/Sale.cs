using System;
using System.Collections.Generic;
using System.Text;

namespace SmartInventoryPOS.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
