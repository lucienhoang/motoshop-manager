using System;
using System.Collections.Generic;
using System.Text;

namespace MotoShop.DTO
{
    public class CatalogItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public catalogItemType Type { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
