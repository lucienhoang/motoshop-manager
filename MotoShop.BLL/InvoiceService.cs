using System;
using System.Collections.Generic;
using System.Text;
using MotoShop.DAL;
using MotoShop.DTO;

namespace MotoShop.BLL
{
    public class InvoiceService
    {
        private readonly InvoiceRepository _repository = new();

        public List<Invoice> Search(string plate, DateTime? date) =>
            _repository.Search(plate.Trim(), date);

        public string? Save(Invoice invoice)
        {
            if (invoice.Lines.Count == 0)
                return "Hóa đơn cần ít nhất một dòng.";
            if (invoice.Lines.Any(line => line.Quantity <= 0))
                return "Số lượng phải lớn hơn 0.";
            if (invoice.Lines.Any(line => line.UnitPrice < 0))
                return "Đơn giá không được âm.";

            invoice.Total = InvoiceCalculator.GetTotal(invoice.Lines);
            invoice.CreatedAt = DateTime.Now;
            _repository.Add(invoice);
            return null;
        }
    }
}
