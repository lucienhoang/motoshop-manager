// Gom nhóm vào tầng DTO để các Entity khác (như CatalogItem) dùng chung trực tiếp

namespace MotoShop.DTO

/// <summary>
/// Một mục trong danh mục
/// </summary>

{
    public class CatalogItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = ""; // Tên phụ tùng hoặc dịch vụ
        public decimal SuggestedPrice { get; set; } // Đơn giá
        public CatalogItemType Type { get; set; } // Phân loại dịch vụ (Part or Labor)
        public bool IsActive { get; set; } = true; // Soft delete
    }
}
