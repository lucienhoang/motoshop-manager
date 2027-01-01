using System;
using System.Collections.Generic;
using System.Text;
using MotoShop.DTO;
using Microsoft.EntityFrameworkCore;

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

        public List<Invoice> Search(string plate, DateTime? date)
        {
            using var db = new AppDbContext();
            var query = db.Invoices.Include(invoicve => invoicve.Lines).AsQueryable();

            if (plate != "")
                query = query.Where(invoice => invoice.PlateNumber.Contains(plate));

            if (date != null)
            {
                var from = date.Value.Date;
                var to = from.AddDays(1);
                query = query.Where(invoice => invoice.CreatedAt >= from && invoice.CreatedAt < to);
            }

            return query.OrderByDescending(invoice => invoice.CreatedAt).Take(200).ToList();
        }

        public List<Invoice> GetFrom(DateTime from)
        {
            using var db = new AppDbContext();
            return db.Invoices.Where(invoice => invoice.CreatedAt >= from).ToList();
        }
    }
}
