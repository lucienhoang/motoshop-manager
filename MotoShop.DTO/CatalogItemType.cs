using System;
using System.Collections.Generic;
using System.Text;

// Gom nhóm vào tầng DTO để các Entity khác (như CatalogItem) dùng chung trực tiếp
namespace MotoShop.DTO

/// <summary>
/// Phân loại hạng mục kinh doanh trong cửa hàng (Dùng cho cột Type của CatalogItem)
/// </summary>

{
    public enum CatalogItemType
    {
        Part, // Phụ tùng
        Labor // Tiền công
    }
}
