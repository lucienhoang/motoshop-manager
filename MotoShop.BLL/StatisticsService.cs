using System;
using System.Collections.Generic;
using System.Text;
using MotoShop.DAL;
using MotoShop.DTO;

namespace MotoShop.BLL
{
    public class StatisticsService
    {
        private readonly InvoiceRepository _repository = new();

        public DashboardData GetDashboard()
        {
            var today = DateTime.Today;
            var thisMonth = new DateTime(today.Year, today.Month, 1);
            var invoices = _repository.GetFrom(thisMonth.AddMonths(-11));

            var days = Enumerable.Range(0, 7)
            .Select(i => today.AddDays(i - 6))
            .Select(day => new RevenuePoint(day.ToString("dd/MM"),
                invoices.Where(x => x.CreatedAt.Date == day).Sum(x => x.Total)))
            .ToList();

            var months = Enumerable.Range(0, 12)
                .Select(i => thisMonth.AddMonths(i - 11))
                .Select(month => new RevenuePoint(month.ToString("MM/yy"),
                    invoices.Where(x => x.CreatedAt.Year == month.Year && x.CreatedAt.Month == month.Month)
                            .Sum(x => x.Total)))
                .ToList();

            return new DashboardData(days[^1].Total, months[^1].Total, days, months);
        }

        public (decimal Revenue, int Count) GetTodaySummary()
        {
            var invoices = _repository.GetFrom(DateTime.Today);
            return (invoices.Sum(x => x.Total), invoices.Count);
        }
    }
}
