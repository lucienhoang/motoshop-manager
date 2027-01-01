using System;
using System.Collections.Generic;
using System.Text;
using MotoShop.DTO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MotoShop.BLL
{
    public static class InvoicePdf
    {
        public static string Create(Invoice invoice)
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "MotoShop");
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, $"HoaDon-{invoice.Id}.pdf");
            Build(invoice).GeneratePdf(path);
            return path;
        }

        public static List<byte[]> CreateImages(Invoice invoice) =>
            Build(invoice)
                .GenerateImages(new ImageGenerationSettings { RasterDpi = 300 })
                .ToList();

        private static Document Build(Invoice invoice)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            var shop = ReadShopInfo();

            return Document.Create(document => document.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(1, Unit.Centimetre);
                page.DefaultTextStyle(style => style.FontSize(10));

                page.Header().Column(column =>
                {
                    column.Item().AlignCenter().Text(shop[0]).FontSize(16).Bold();
                    column.Item().AlignCenter().Text(shop[1]);
                    column.Item().PaddingTop(10).AlignCenter().Text($"HÓA ĐƠN SỐ {invoice.Id}").Bold();
                    column.Item().Text($"Ngày: {invoice.CreatedAt:dd/MM/yyyy HH:mm}");
                    column.Item().Text($"Biển số: {invoice.PlateNumber}");
                    column.Item().Text($"Khách: {invoice.CustomerName}");
                });
                page.Content().PaddingVertical(10).Column(column =>
                {
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Tên").Bold();
                            header.Cell().AlignRight().Text("SL").Bold();
                            header.Cell().AlignRight().Text("Đơn giá").Bold();
                            header.Cell().AlignRight().Text("Thành tiền").Bold();
                        });

                        foreach (var line in invoice.Lines)
                        {
                            table.Cell().Text(line.ItemName);
                            table.Cell().AlignRight().Text($"{line.Quantity}");
                            table.Cell().AlignRight().Text($"{line.UnitPrice:N0}");
                            table.Cell().AlignRight().Text($"{line.Quantity * line.UnitPrice:N0}");
                        }
                    });

                    column.Item().PaddingTop(10).AlignRight().Text($"Tổng tiền: {invoice.Total:N0} đ").FontSize(13).Bold();
                    column.Item().Text($"Bằng chữ: {VietnameseMoney.ToWords(invoice.Total)}").Italic();
                });

                page.Footer().AlignCenter().Text("Cám ơn quý khách!");
            }));
        }

        private static string[] ReadShopInfo()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "shop.txt");
            string[] lines = File.Exists(path) ? File.ReadAllLines(path) : [];
            return lines.Length >= 2 ? lines : ["TIỆM SỬA XE", "Địa chỉ: ... - ĐT: ..."];
        }
    }
}
