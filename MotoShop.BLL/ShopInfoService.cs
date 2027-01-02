using System;
using System.Collections.Generic;
using System.Text;
using MotoShop.DAL;
using MotoShop.DTO;


namespace MotoShop.BLL
{
    public class ShopInfoService
    {
        private readonly ShopInfoRepository _repository = new();

        public ShopInfo Get() => _repository.Get();

        public string? Save(ShopInfo info)
        {
            if (string.IsNullOrWhiteSpace(info.Name))
                return "Vui lòng nhập tên tiệm.";

            _repository.Save(info);
            return null;
        }
    }
}
