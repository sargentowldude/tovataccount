using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using TovarAccounting.Data;
using TovarAccounting.Models;

namespace TovarAccounting.Services
{
    public class PdfExportService
    {
        public void ExportToPdf(string fileName, List<Product> products, List<Sale> sales, DateTime reportDate)
        {
            var writer = new PdfWriter(fileName);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf, PageSize.A4);
            
            document.SetMargins(40, 40, 40, 40);

            // Загружаем шрифт с поддержкой кириллицы
            var fontPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fonts", "Arial.ttf");
            PdfFont font;
            
            // Пробуем загрузить Arial, если нет - используем встроенный
            if (File.Exists(fontPath))
            {
                font = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);
            }
            else
            {
                // Пытаемся использовать стандартный шрифт с кодировкой
                font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            }

            // Заголовок
            var title = new Paragraph("ОТЧЁТ ПО УЧЁТУ ТОВАРА")
                .SetFontSize(24)
                .SetBold()
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(10);
            title.SetFont(font);
            document.Add(title);

            var subtitle = new Paragraph($"Дата формирования: {reportDate:dd.MM.yyyy HH:mm}")
                .SetFontSize(11)
                .SetItalic()
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(30);
            subtitle.SetFont(font);
            document.Add(subtitle);

            // Текущие остатки
            document.Add(CreateSectionTitle("ТЕКУЩИЕ ОСТАТКИ ТОВАРА", font));
            
            if (products.Any())
            {
                var productsTable = CreateProductsTable(products, font);
                document.Add(productsTable);
                
                var totalValue = products.Sum(p => p.Quantity * p.PurchasePrice);
                var totalText = new Paragraph($"Общая стоимость товара: {totalValue:F2} ₽")
                    .SetFontSize(12)
                    .SetBold()
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetMarginTop(10);
                totalText.SetFont(font);
                document.Add(totalText);
            }
            else
            {
                var emptyText = new Paragraph("Товары отсутствуют")
                    .SetItalic()
                    .SetTextAlignment(TextAlignment.CENTER);
                emptyText.SetFont(font);
                document.Add(emptyText);
            }

            document.Add(new Paragraph("\n"));

            // История продаж
            document.Add(CreateSectionTitle("ИСТОРИЯ ПРОДАЖ", font));
            
            if (sales.Any())
            {
                var salesTable = CreateSalesTable(sales, font);
                document.Add(salesTable);
                
                var totalSales = sales.Sum(s => s.SalePrice);
                var totalProfit = sales.Sum(s => s.Profit);
                
                var summary = new Paragraph()
                    .SetFontSize(12)
                    .SetMarginTop(10);
                summary.SetFont(font);
                summary.Add(new Text($"Всего продаж: {totalSales:F2} ₽").SetBold());
                summary.Add(new Text(" | "));
                summary.Add(new Text($"Общая прибыль: {totalProfit:F2} ₽").SetBold());
                summary.SetTextAlignment(TextAlignment.RIGHT);
                
                document.Add(summary);
            }
            else
            {
                var emptyText = new Paragraph("Продажи отсутствуют")
                    .SetItalic()
                    .SetTextAlignment(TextAlignment.CENTER);
                emptyText.SetFont(font);
                document.Add(emptyText);
            }

            // Подвал
            document.Add(new Paragraph("\n\n────────────────────────────────────────\n")
                .SetTextAlignment(TextAlignment.CENTER));
            
            var footer = new Paragraph("Учёт товара © " + reportDate.Year)
                .SetFontSize(9)
                .SetItalic()
                .SetTextAlignment(TextAlignment.CENTER);
            footer.SetFont(font);
            document.Add(footer);

            document.Close();
        }

        private Paragraph CreateSectionTitle(string text, PdfFont font)
        {
            var paragraph = new Paragraph(text)
                .SetFontSize(16)
                .SetBold()
                .SetFontColor(new DeviceRgb(51, 51, 51))
                .SetBackgroundColor(new DeviceRgb(240, 240, 240))
                .SetPadding(8)
                .SetMarginBottom(15)
                .SetMarginTop(5);
            paragraph.SetFont(font);
            return paragraph;
        }

        private Table CreateProductsTable(List<Product> products, PdfFont font)
        {
            float[] columnWidths = { 20, 25, 25, 15, 15 };
            var table = new Table(UnitValue.CreatePercentArray(columnWidths))
                .UseAllAvailableWidth();
            
            var headers = new[] { "Категория", "Бренд", "Вкус", "Кол-во", "Цена (₽)" };
            foreach (var header in headers)
            {
                var cellText = new Paragraph(header).SetBold().SetFontSize(10);
                cellText.SetFont(font);
                
                var cell = new Cell()
                    .Add(cellText)
                    .SetBackgroundColor(new DeviceRgb(70, 130, 180))
                    .SetFontColor(ColorConstants.WHITE)
                    .SetPadding(8)
                    .SetTextAlignment(TextAlignment.CENTER);
                table.AddHeaderCell(cell);
            }

            foreach (var product in products)
            {
                table.AddCell(CreateCell(product.Category, font));
                table.AddCell(CreateCell(product.Brand, font));
                table.AddCell(CreateCell(product.Flavor, font));
                table.AddCell(CreateCell(product.Quantity.ToString(), font, TextAlignment.CENTER));
                table.AddCell(CreateCell($"{product.PurchasePrice:F2}", font, TextAlignment.RIGHT));
            }

            return table;
        }

        private Table CreateSalesTable(List<Sale> sales, PdfFont font)
        {
            float[] columnWidths = { 35, 20, 25, 20 };
            var table = new Table(UnitValue.CreatePercentArray(columnWidths))
                .UseAllAvailableWidth();
            
            var headers = new[] { "Товар", "Дата продажи", "Цена (₽)", "Прибыль (₽)" };
            foreach (var header in headers)
            {
                var cellText = new Paragraph(header).SetBold().SetFontSize(10);
                cellText.SetFont(font);
                
                var cell = new Cell()
                    .Add(cellText)
                    .SetBackgroundColor(new DeviceRgb(70, 130, 180))
                    .SetFontColor(ColorConstants.WHITE)
                    .SetPadding(8)
                    .SetTextAlignment(TextAlignment.CENTER);
                table.AddHeaderCell(cell);
            }

            foreach (var sale in sales)
            {
                table.AddCell(CreateCell(sale.ProductName, font));
                table.AddCell(CreateCell(sale.SaleDate.ToString("dd.MM.yyyy HH:mm"), font, TextAlignment.CENTER));
                table.AddCell(CreateCell($"{sale.SalePrice:F2}", font, TextAlignment.RIGHT));
                table.AddCell(CreateCell($"{sale.Profit:F2}", font, TextAlignment.RIGHT));
            }

            return table;
        }

        private Cell CreateCell(string text, PdfFont font, TextAlignment alignment = TextAlignment.LEFT)
        {
            var paragraph = new Paragraph(text).SetFontSize(9);
            paragraph.SetFont(font);

            return new Cell()
                .Add(paragraph)
                .SetPadding(6)
                .SetTextAlignment(alignment)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                .SetBorder(iText.Layout.Borders.Border.NO_BORDER);
        }

        public void ExportPriceListToPdf(string fileName, List<Product> products)
        {
            var writer = new PdfWriter(fileName);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf, PageSize.A4);

            document.SetMargins(40, 40, 40, 40);

            var fontPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fonts", "Arial.ttf");
            PdfFont font;

            if (File.Exists(fontPath))
            {
                font = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);
            }
            else
            {
                font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
            }

            var db = new DatabaseHelper(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tovar.db"));

            // Заголовок
            var title = new Paragraph("ПРАЙС-ЛИСТ")
                .SetFontSize(24)
                .SetBold()
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(10);
            title.SetFont(font);
            document.Add(title);

            var subtitle = new Paragraph($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")
                .SetFontSize(11)
                .SetItalic()
                .SetTextAlignment(TextAlignment.CENTER)
                .SetMarginBottom(30);
            subtitle.SetFont(font);
            document.Add(subtitle);

            // Таблица товаров с ценами
            document.Add(CreateSectionTitle("НАЛИЧИЕ ТОВАРА И ЦЕНЫ", font));

            if (products.Any())
            {
                float[] columnWidths = { 18, 22, 22, 13, 25 };
                var table = new Table(UnitValue.CreatePercentArray(columnWidths))
                    .UseAllAvailableWidth();

                var headers = new[] { "Категория", "Бренд", "Вкус", "Кол-во", "Цена (₽)" };
                foreach (var header in headers)
                {
                    var cellText = new Paragraph(header).SetBold().SetFontSize(10);
                    cellText.SetFont(font);

                    var cell = new Cell()
                        .Add(cellText)
                        .SetBackgroundColor(new DeviceRgb(70, 130, 180))
                        .SetFontColor(ColorConstants.WHITE)
                        .SetPadding(8)
                        .SetTextAlignment(TextAlignment.CENTER);
                    table.AddHeaderCell(cell);
                }

                foreach (var product in products)
                {
                    // Получаем глобальный прайс-лист
                    var priceList = db.GetPriceList();
                    string priceDisplay;
                    if (priceList.Any())
                    {
                        priceDisplay = string.Join(", ", priceList.Select(v => $"{v.Label}: {v.Price:F2} ₽"));
                    }
                    else
                    {
                        priceDisplay = "—";
                    }

                    table.AddCell(CreateCell(product.Category, font));
                    table.AddCell(CreateCell(product.Brand, font));
                    table.AddCell(CreateCell(product.Flavor, font));
                    table.AddCell(CreateCell(product.Quantity.ToString(), font, TextAlignment.CENTER));
                    table.AddCell(CreateCell(priceDisplay, font, TextAlignment.LEFT));
                }

                document.Add(table);

                var totalItems = products.Sum(p => p.Quantity);
                var totalText = new Paragraph($"Всего единиц товара: {totalItems}")
                    .SetFontSize(12)
                    .SetBold()
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetMarginTop(10);
                totalText.SetFont(font);
                document.Add(totalText);
            }
            else
            {
                var emptyText = new Paragraph("Товары отсутствуют")
                    .SetItalic()
                    .SetTextAlignment(TextAlignment.CENTER);
                emptyText.SetFont(font);
                document.Add(emptyText);
            }

            // Подвал
            document.Add(new Paragraph("\n\n────────────────────────────────────────\n")
                .SetTextAlignment(TextAlignment.CENTER));

            var footer = new Paragraph("Учёт товара © " + DateTime.Now.Year)
                .SetFontSize(9)
                .SetItalic()
                .SetTextAlignment(TextAlignment.CENTER);
            footer.SetFont(font);
            document.Add(footer);

            document.Close();
        }
    }
}
