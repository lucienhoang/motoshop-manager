using System;
using System.Collections.Generic;
using System.Text;
using MotoShop.DTO;

namespace MotoShop.DAL
{
    public class InvoiceRepository
    {
        public void Add(Invoice invoice)
        {
            using var db = new AppDbContext();
            db.Invoices.Add(invoice);
            db.SaveChanges();
        }
    }
}
