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

            var db = new DatabaseHelper(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tovar.db"));

            // Получаем цвета категорий и брендов
            var categoryColors = new Dictionary<string, string>();
            var brandColors = new Dictionary<string, string>();

            try
            {
                var categories = db.GetCategoriesWithDetails();
                foreach (var (id, name, color) in categories)
                    categoryColors[name] = color;
            }
            catch { }

            try
            {
                var brands = db.GetBrandsWithDetails();
                foreach (var (id, name, catId, color) in brands)
                    brandColors[name] = color;
            }
            catch { }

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
                var productsTable = CreateProductsTable(products, font, categoryColors, brandColors);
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

        private Table CreateProductsTable(List<Product> products, PdfFont font, Dictionary<string, string> categoryColors, Dictionary<string, string> brandColors)
        {
            float[] columnWidths = { 90, 110, 140, 60, 100 };
            var table = new Table(UnitValue.CreatePointArray(columnWidths));
            table.SetFixedLayout();
            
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
                string? catColor = null;
                categoryColors.TryGetValue(product.Category, out catColor);

                string? brandColor = null;
                brandColors.TryGetValue(product.Brand, out brandColor);

                // Категория
                var catCell = new Paragraph(product.Category).SetFontSize(9).SetFont(font);
                var catCellObj = new Cell().Add(catCell).SetPadding(6).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                if (!string.IsNullOrEmpty(catColor) && catColor != "#CCCCCC")
                    catCellObj.SetBackgroundColor(ParseColorHex(catColor));
                table.AddCell(catCellObj);

                // Бренд
                var brandCell = new Paragraph(product.Brand).SetFontSize(9).SetFont(font);
                var brandCellObj = new Cell().Add(brandCell).SetPadding(6).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                if (!string.IsNullOrEmpty(brandColor) && brandColor != "#CCCCCC")
                    brandCellObj.SetBackgroundColor(ParseColorHex(brandColor));
                table.AddCell(brandCellObj);

                // Вкус
                var flavorCell = CreateCell(product.Flavor, font);
                flavorCell.SetMaxWidth(110);
                table.AddCell(flavorCell);

                // Количество
                table.AddCell(CreateCell(product.Quantity.ToString(), font, TextAlignment.CENTER));

                // Цена закупки
                table.AddCell(CreateCell($"{product.PurchasePrice:F2}", font, TextAlignment.RIGHT));
            }

            return table;
        }

        private Table CreateSalesTable(List<Sale> sales, PdfFont font)
        {
            float[] columnWidths = { 230, 110, 80, 80 };
            var table = new Table(UnitValue.CreatePointArray(columnWidths));
            table.SetFixedLayout();
            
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

        private Cell CreateCell(string text, PdfFont font, TextAlignment alignment, string? bgColorHex, bool useBgColor)
        {
            var paragraph = new Paragraph(text).SetFontSize(9);
            paragraph.SetFont(font);

            var cell = new Cell()
                .Add(paragraph)
                .SetPadding(6)
                .SetTextAlignment(alignment)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                .SetBorder(iText.Layout.Borders.Border.NO_BORDER);

            if (useBgColor && !string.IsNullOrEmpty(bgColorHex) && bgColorHex != "#CCCCCC")
            {
                var c = ParseColorHex(bgColorHex);
                cell.SetBackgroundColor(c);
            }

            return cell;
        }

        private static DeviceRgb ParseColorHex(string hex)
        {
            try
            {
                hex = hex.TrimStart('#');
                var r = Convert.ToByte(hex.Substring(0, 2), 16);
                var g = Convert.ToByte(hex.Substring(2, 2), 16);
                var b = Convert.ToByte(hex.Substring(4, 2), 16);
                return new DeviceRgb(r, g, b);
            }
            catch
            {
                return new DeviceRgb(255, 255, 255);
            }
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
                // Получаем цвета категорий и брендов (с защитой от старых баз)
                var categoryColors = new Dictionary<string, string>();
                var brandColors = new Dictionary<string, string>();

                try
                {
                    var categories = db.GetCategoriesWithDetails();
                    foreach (var (id, name, color) in categories)
                        categoryColors[name] = color;
                }
                catch { }

                try
                {
                    var brands = db.GetBrandsWithDetails();
                    foreach (var (id, name, catId, color) in brands)
                        brandColors[name] = color;
                }
                catch { }

                float[] columnWidths = { 90, 110, 110, 50, 70, 70 };
                var table = new Table(UnitValue.CreatePointArray(columnWidths));
                table.SetFixedLayout();

                var headers = new[] { "Категория", "Бренд", "Вкус", "Кол-во", "Розн. (₽)", "Опт (₽)" };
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
                    string? catColor = null;
                    categoryColors.TryGetValue(product.Category, out catColor);

                    string? brandColor = null;
                    brandColors.TryGetValue(product.Brand, out brandColor);

                    // Категория
                    var catCell = new Paragraph(product.Category).SetFontSize(9).SetFont(font);
                    var catCellObj = new Cell().Add(catCell).SetPadding(6).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                    if (!string.IsNullOrEmpty(catColor) && catColor != "#CCCCCC")
                        catCellObj.SetBackgroundColor(ParseColorHex(catColor));
                    table.AddCell(catCellObj);

                    // Бренд
                    var brandCell = new Paragraph(product.Brand).SetFontSize(9).SetFont(font);
                    var brandCellObj = new Cell().Add(brandCell).SetPadding(6).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                    if (!string.IsNullOrEmpty(brandColor) && brandColor != "#CCCCCC")
                        brandCellObj.SetBackgroundColor(ParseColorHex(brandColor));
                    table.AddCell(brandCellObj);

                    // Вкус
                    var flavorCell = CreateCell(product.Flavor, font);
                    flavorCell.SetMaxWidth(110);
                    table.AddCell(flavorCell);

                    // Количество
                    table.AddCell(CreateCell(product.Quantity.ToString(), font, TextAlignment.CENTER));

                    // Розничная цена
                    table.AddCell(CreateCell(product.RetailPrice > 0 ? product.RetailPrice.ToString("F2") : "—", font, TextAlignment.RIGHT));

                    // Оптовая цена
                    table.AddCell(CreateCell(product.WholesalePrice > 0 ? product.WholesalePrice.ToString("F2") : "—", font, TextAlignment.RIGHT));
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

        public void ExportSelectedProductsPriceListToPdf(string fileName, List<Product> products)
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
            var title = new Paragraph("ПРАЙС-ЛИСТ ВЫБРАННЫХ ТОВАРОВ")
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
            document.Add(CreateSectionTitle("ВЫБРАННЫЕ ТОВАРЫ", font));

            if (products.Any())
            {
                var categoryColors = new Dictionary<string, string>();
                var brandColors = new Dictionary<string, string>();

                try
                {
                    var categories = db.GetCategoriesWithDetails();
                    foreach (var (id, name, color) in categories)
                        categoryColors[name] = color;
                }
                catch { }

                try
                {
                    var brands = db.GetBrandsWithDetails();
                    foreach (var (id, name, catId, color) in brands)
                        brandColors[name] = color;
                }
                catch { }

                float[] columnWidths = { 90, 110, 110, 50, 70, 70 };
                var table = new Table(UnitValue.CreatePointArray(columnWidths));
                table.SetFixedLayout();

                var headers = new[] { "Категория", "Бренд", "Вкус", "Кол-во", "Розн. (₽)", "Опт (₽)" };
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
                    string? catColor = null;
                    categoryColors.TryGetValue(product.Category, out catColor);

                    string? brandColor = null;
                    brandColors.TryGetValue(product.Brand, out brandColor);

                    // Категория
                    var catCell = new Paragraph(product.Category).SetFontSize(9).SetFont(font);
                    var catCellObj = new Cell().Add(catCell).SetPadding(6).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                    if (!string.IsNullOrEmpty(catColor) && catColor != "#CCCCCC")
                        catCellObj.SetBackgroundColor(ParseColorHex(catColor));
                    table.AddCell(catCellObj);

                    // Бренд
                    var brandCell = new Paragraph(product.Brand).SetFontSize(9).SetFont(font);
                    var brandCellObj = new Cell().Add(brandCell).SetPadding(6).SetBorder(iText.Layout.Borders.Border.NO_BORDER);
                    if (!string.IsNullOrEmpty(brandColor) && brandColor != "#CCCCCC")
                        brandCellObj.SetBackgroundColor(ParseColorHex(brandColor));
                    table.AddCell(brandCellObj);

                    // Вкус
                    var flavorCell = CreateCell(product.Flavor, font);
                    flavorCell.SetMaxWidth(110);
                    table.AddCell(flavorCell);

                    // Количество
                    table.AddCell(CreateCell(product.Quantity.ToString(), font, TextAlignment.CENTER));

                    // Розничная цена
                    table.AddCell(CreateCell(product.RetailPrice > 0 ? product.RetailPrice.ToString("F2") : "—", font, TextAlignment.RIGHT));

                    // Оптовая цена
                    table.AddCell(CreateCell(product.WholesalePrice > 0 ? product.WholesalePrice.ToString("F2") : "—", font, TextAlignment.RIGHT));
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
