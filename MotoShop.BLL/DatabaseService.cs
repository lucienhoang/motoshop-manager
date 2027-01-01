using System;
using System.Collections.Generic;
using System.Text;
using MotoShop.DAL;


namespace MotoShop.BLL
{
    public static class DatabaseService
    {
        public static void Initialize() => DatabaseInitializer.Migrate();
    }
}
