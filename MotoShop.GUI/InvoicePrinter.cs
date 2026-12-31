using System.Drawing.Printing;

namespace MotoShop.GUI;

internal static class InvoicePrinter
{
    public static void Print(List<byte[]> pages)
    {
        using var document = new PrintDocument();

        var a5 = document.PrinterSettings.PaperSizes.Cast<PaperSize>()
            .FirstOrDefault(size => size.Kind == PaperKind.A5);
        if (a5 != null) document.DefaultPageSettings.PaperSize = a5;

        int index = 0;
        document.BeginPrint += (_, _) => index = 0;
        document.PrintPage += (_, e) =>
        {
            using var stream = new MemoryStream(pages[index]);
            using var image = Image.FromStream(stream);

            float scale = Math.Min(
                (float)e.PageBounds.Width / image.Width,
                (float)e.PageBounds.Height / image.Height);

            e.Graphics!.DrawImage(image, 0, 0, image.Width * scale, image.Height * scale);

            e.HasMorePages = ++index < pages.Count;
        };

        using var preview = new PreviewDialog
        {
            Document = document,
            Text = "Xem trước: Enter để in, Esc để đóng",
            WindowState = FormWindowState.Maximized
        };
        preview.ShowDialog();
    }

    private class PreviewDialog : PrintPreviewDialog
    {
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                Document!.Print();
                Close();
                return true;
            }
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}