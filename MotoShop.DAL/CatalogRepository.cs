using System;
using System.Collections.Generic;
using System.Text;
using MotoShop.DTO;


namespace MotoShop.DAL
{
    public class CatalogRepository
    {
        public List<CatalogItem> GetActive()
        {
            using var db = new AppDbContext();
            return db.CatalogItems
                .Where(item => item.IsActive)
                .OrderBy(item => item.Name)
                .ToList();
        }

        public void Save(CatalogItem item)
        {
            using var db = new AppDbContext();
            db.CatalogItems.Update(item);
            db.SaveChanges();
        }
    }
}
