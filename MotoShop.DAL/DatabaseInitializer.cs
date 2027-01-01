using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;


namespace MotoShop.DAL
{
    public static class DatabaseInitializer
    {
        public static void Migrate()
        {
            using var db = new AppDbContext();
            db.Database.Migrate();
        }
    }
}
