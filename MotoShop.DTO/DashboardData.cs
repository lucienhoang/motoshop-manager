using System;
using System.Collections.Generic;
using System.Text;

namespace MotoShop.DTO
{
    public record RevenuePoint(string Label, decimal Total);

    public record DashboardData
    (
        decimal Today,
        decimal ThisMonth,
        List<RevenuePoint> Last7Days,
        List<RevenuePoint> Last12Months
    );
}
