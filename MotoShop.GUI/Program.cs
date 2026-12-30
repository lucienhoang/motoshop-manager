using System.Globalization;

namespace MotoShop.GUI;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize(); // Thiết lập giao diện mặc định
        Application.Run(new HomeForm()); // Mở cửa sổ và giữ app chạy đến khi đóng cửa sổ
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("vi-VN");
        CultureInfo.CurrentCulture = new CultureInfo("vi-VN");
    }    
}