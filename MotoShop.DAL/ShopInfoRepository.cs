using System;
using System.Collections.Generic;
using System.Text;
using MotoShop.DTO;


namespace MotoShop.DAL
{
    public class ShopInfoRepository
    {
        private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "shop.txt");

        public ShopInfo Get()
        {
            var info = new ShopInfo();
            if (!File.Exists(FilePath)) return info;

            string[] lines = File.ReadAllLines(FilePath);
            if (lines.Length > 0) info.Name = lines[0];
            if (lines.Length > 1) info.Address = lines[1];
            if (lines.Length > 2) info.Phone = lines[2];
            if (lines.Length > 3) info.ThankYouMessage = lines[3];
            return info;
        }

        public void Save(ShopInfo info) =>
            File.WriteAllLines(FilePath, [info.Name, info.Address, info.Phone, info.ThankYouMessage]);
    }
}
