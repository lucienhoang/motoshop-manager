using MotoShop.BLL;

namespace MotoShop.GUI;

public partial class HomeForm : Form
{
    public HomeForm()
    {
        InitializeComponent();
        Theme.Apply(this, btnNewInvoice);
        Load += (_, _) => ShowSummary();
        btnNewInvoice.Text = "Tạo hóa đơn\n(F2)";
        btnInvoiceList.Text = "Danh sách hóa đơn\n(F3)";
        btnDashboard.Text = "Thống kê\n(F4)";
        btnSettings.Text = "Cài đặt (F5)";
        btnSettings.Click += (_, _) => OpenScreen(new SettingsForm());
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

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        Button? button = keyData switch
        {
            Keys.F2 => btnNewInvoice,
            Keys.F3 => btnInvoiceList,
            Keys.F4 => btnDashboard,
            Keys.F5 => btnSettings,
            _ => null
        };
        if (button == null) return base.ProcessCmdKey(ref msg, keyData);

        button.PerformClick();
        return true;
    }

    private void HomeForm_Load(object sender, EventArgs e)
    {

    }
}
