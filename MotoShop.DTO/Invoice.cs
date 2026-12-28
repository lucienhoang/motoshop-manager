using System;
using System.Collections.Generic;
using System.Text;

namespace MotoShop.DTO

/// <summary>
/// Phần đầu hóa đơn
/// </summary>

{
    public class Invoice
    {
        public int Id { get; set; } // Số hóa đơn
        public DateTime CreatedAt { get; set; } = DateTime.Now; // Ngày tạo 
        public string PlateNumber { get; set; } = ""; // Biển số xe
        public string CustomerName { get; set; } = ""; // Tên khách
        public string? Phone { get; set; } // Số điện thoại khách, có thể null
        public string? Note { get; set; } // Ghi chú, có thể null
        public decimal Total { get; set; } // Tổng tiền
        public List<InvoiceLine> Lines { get; set; } = new(); // Tạo danh sách rỗng chứa các dòng chi tiết hóa đơn

    }
}
