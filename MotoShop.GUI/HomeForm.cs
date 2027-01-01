using MotoShop.BLL;

namespace MotoShop.GUI;

public partial class HomeForm : Form
{
    public HomeForm()
    {
        InitializeComponent();
        Load += (_, _) => ShowSummary();
    }

    private void btnNewInvoice_Click(object sender, EventArgs e)
    {
        OpenScreen(new NewInvoiceForm());
    }

    private void btnInvoiceList_Click(object sender, EventArgs e)
    {
        OpenScreen(new InvoiceListForm());
    }

    private void btnDashboard_Click(object sender, EventArgs e)
    {
        OpenScreen(new DashboardForm());
    }

    private void OpenScreen(Form screen)
    {
        using (screen)
        {
            screen.ShowDialog(this);
        }

        ShowSummary();
    }

    private void ShowSummary()
    {
        try
        {
            var (revenue, count) = new StatisticsService().GetTodaySummary();
            lblTodayRevenue.Text = $"Doanh thu hôm nay: {revenue:N0} đ";
            lblTodayCount.Text = $"Số hóa đơn hôm nay: {count}";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được số liệu: " + ex.Message);
        }
    }

    private void HomeForm_Load(object sender, EventArgs e)
    {

    }
}
