namespace MotoShop.GUI;

public partial class HomeForm : Form
{
    public HomeForm()
    {
        InitializeComponent();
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
    }

    private void HomeForm_Load(object sender, EventArgs e)
    {

    }
}
