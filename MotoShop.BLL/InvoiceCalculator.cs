using MotoShop.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace MotoShop.BLL
{
    public static class InvoiceCalculator
    {
        public static decimal GetTotal(IEnumerable<InvoiceLine> lines) =>
            lines.Sum(line => line.Quantity * line.UnitPrice);
    }
}
