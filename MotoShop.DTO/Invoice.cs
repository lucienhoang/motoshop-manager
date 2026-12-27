using System;
using System.Collections.Generic;
using System.Text;

namespace MotoShop.DTO
{
    public class Invoice
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string PlateNumber { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string? Phone { get; set; }
        public string? Note { get; set; }
        public decimal Total { get; set; }
        public List<InvoiceLine> Lines { get; set; } = new();

    }
}
