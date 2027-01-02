using System;
using System.Collections.Generic;
using System.Text;
using MotoShop.DAL;
using MotoShop.DTO;

namespace MotoShop.BLL
{
    public class CatalogService
    {
        private readonly CatalogRepository _repository = new();

        public List<CatalogItem> GetActive() => _repository.GetActive();

        public string? Save(CatalogItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Name))
                return "Vui lòng nhập tên.";
            if (item.SuggestedPrice < 0)
                return "Giá không được âm.";
            if (GetActive().Any(x => x.Id != item.Id &&
                    string.Equals(x.Name, item.Name, StringComparison.CurrentCultureIgnoreCase)))
                return "Tên này đã có trong danh mục.";

            _repository.Save(item);
            return null;
        }

        public void Hide(CatalogItem item)
        {
            item.IsActive = false;
            _repository.Save(item);
        }
    }
}
