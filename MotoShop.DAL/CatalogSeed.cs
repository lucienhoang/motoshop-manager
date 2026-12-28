using System;
using System.Collections.Generic;
using System.Text;
using MotoShop.DTO;

namespace MotoShop.DAL;

internal static class CatalogSeed
{
    public static CatalogItem[] Items =>
        [
            new() { Id = 1, Name = "Nhớt máy", Type = CatalogItemType.Part, SuggestedPrice = 120000 },
            new() { Id = 2, Name = "Bugi", Type = CatalogItemType.Part, SuggestedPrice = 40000 },
            new() { Id = 3, Name = "Má phanh", Type = CatalogItemType.Part, SuggestedPrice = 80000 },
            new() { Id = 4, Name = "Ruột xe", Type = CatalogItemType.Part, SuggestedPrice = 70000 },
            new() { Id = 5, Name = "Bình ắc quy", Type = CatalogItemType.Part, SuggestedPrice = 350000 },
            new() { Id = 6, Name = "Công thay nhớt", Type = CatalogItemType.Labor, SuggestedPrice = 20000 },
            new() { Id = 7, Name = "Công vá ruột", Type = CatalogItemType.Labor, SuggestedPrice = 30000 },
            new() { Id = 8, Name = "Công bảo dưỡng", Type = CatalogItemType.Labor, SuggestedPrice = 150000 }
        ];
}
