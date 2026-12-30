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
    }
}
