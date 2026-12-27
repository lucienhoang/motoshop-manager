using System;
using System.Collections.Generic;
using System.Text;

namespace MotoShop.DTO
{
    public class InvoiceLine
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public int? CatalogItemId { get; set; }
        public CatalogItem? CatalogItem { get; set; }
        public string ItemName { get; set; } = "";
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }


    }
}
