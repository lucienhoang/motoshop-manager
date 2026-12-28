using System;
using System.Collections.Generic;
using System.Text;

namespace MotoShop.DTO

/// <summary>
/// Một dòng trong hóa đơn
/// </summary>

{
    public class InvoiceLine
    {
        public int Id { get; set; } // Khóa chính
        public int InvoiceId { get; set; } // Khóa ngoại bắt buộc
        public int? CatalogItemId { get; set; } // Khóa ngoại tùy chọn
        public CatalogItem? CatalogItem { get; set; } // Thuộc tính điều hướng
        public string ItemName { get; set; } = ""; // Tên món hàng tại thời điểm bán
        public int Quantity { get; set; } // Số lượng
        public decimal UnitPrice { get; set; } // Đơn giá thực tế lúc bán
    }
}
