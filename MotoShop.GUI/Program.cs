using System.Globalization;
using MotoShop.BLL;

namespace MotoShop.GUI;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("vi-VN");
        CultureInfo.CurrentCulture = new CultureInfo("vi-VN");
        ApplicationConfiguration.Initialize(); // Thiết lập giao diện mặc định

        try
        {
            DatabaseService.Initialize();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không kết nối được cơ sở dữ liệu: " + ex.Message);
            return;
        }

        Application.Run(new HomeForm()); // Mở cửa sổ và giữ app chạy đến khi đóng cửa sổ
    }    
}