using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using System;
using System.Data;
using System.IO;

namespace MarineCore.Services
{
    public static class ExportInvoiceRenderer
    {
        private static readonly Color BrandColor = Color.FromRgb(0x0B, 0x4F, 0x6C);
        private static readonly Color AccentColor = Color.FromRgb(0x1B, 0x8A, 0xB8);
        private static readonly Color LightGray = Color.FromRgb(0xF2, 0xF2, 0xF2);
        private static readonly Color MidGray = Color.FromRgb(0x88, 0x88, 0x88);
        private static readonly Color TextColor = Color.FromRgb(0x22, 0x22, 0x22);
        private static readonly Color PaidGreen = Color.FromRgb(0x1E, 0x7A, 0x3C);
        private static readonly Color UnpaidAmber = Color.FromRgb(0xB0, 0x6A, 0x00);

        public static byte[] Render(DataRow invoice, DataTable services)
        {
            Document document = new Document();
            document.Info.Title = "Invoice " + SafeString(invoice, "InvoiceID");
            document.Info.Author = "MarineCore";

            Style normal = document.Styles["Normal"];
            normal.Font.Name = "Helvetica";
            normal.Font.Size = 10;
            normal.Font.Color = TextColor;

            Section section = document.AddSection();
            section.PageSetup.TopMargin = "1.5cm";
            section.PageSetup.BottomMargin = "1.5cm";
            section.PageSetup.LeftMargin = "1.5cm";
            section.PageSetup.RightMargin = "1.5cm";

            AddHeader(section, invoice);
            AddBillToAndInvoiceInfo(section, invoice);
            AddServicesSection(section, services);
            AddTotals(section, invoice);
            AddFooter(section);

            PdfDocumentRenderer renderer = new PdfDocumentRenderer(true);
            renderer.Document = document;
            renderer.RenderDocument();

            using (MemoryStream stream = new MemoryStream())
            {
                renderer.PdfDocument.Save(stream, false);
                return stream.ToArray();
            }
        }

        private static void AddHeader(Section section, DataRow invoice)
        {
            Table header = section.AddTable();
            header.AddColumn("10cm");
            header.AddColumn("8cm");
            header.Borders.Width = 0;

            Row row = header.AddRow();
            row.Shading.Color = BrandColor;
            row.Height = "2.6cm";
            row.VerticalAlignment = VerticalAlignment.Center;

            Cell left = row.Cells[0];
            left.Format.Alignment = ParagraphAlignment.Left;
            left.Format.LeftIndent = "0.6cm";

            Paragraph name = left.AddParagraph("MarineCore");
            name.Format.Font.Size = 22;
            name.Format.Font.Bold = true;
            name.Format.Font.Color = Colors.White;
            name.Format.SpaceAfter = "0.15cm";

            Paragraph tagline = left.AddParagraph(
                "Marine Engine Services  ·  Marina Bay  ·  (555) 123-4567");
            tagline.Format.Font.Size = 8;
            tagline.Format.Font.Color = Colors.White;
            tagline.Format.Font.Italic = true;

            Cell right = row.Cells[1];
            right.Format.Alignment = ParagraphAlignment.Right;
            right.Format.RightIndent = "0.6cm";

            Paragraph title = right.AddParagraph("INVOICE");
            title.Format.Font.Size = 26;
            title.Format.Font.Bold = true;
            title.Format.Font.Color = Colors.White;
            title.Format.SpaceAfter = "0.1cm";

            Paragraph number = right.AddParagraph(
                "#" + SafeString(invoice, "InvoiceID"));
            number.Format.Font.Size = 10;
            number.Format.Font.Color = Colors.White;
            number.Format.SpaceAfter = "0.08cm";

            string status = SafeString(invoice, "Status");
            bool isPaid = status == "Paid";

            Paragraph statusParagraph = right.AddParagraph();

            statusParagraph.Format.Alignment = ParagraphAlignment.Right;
            statusParagraph.Format.SpaceAfter = "0";

            FormattedText statusText =
                statusParagraph.AddFormattedText(
                    "  " + status.ToUpperInvariant() + "  ");

            statusText.Font.Bold = true;
            statusText.Font.Size = 8;
            statusText.Font.Color = isPaid
                ? Color.FromRgb(0x0E, 0x3D, 0x1E)
                : Color.FromRgb(0x4A, 0x2C, 0x00);

            statusParagraph.Format.Shading.Color = isPaid
                ? Color.FromRgb(0xBF, 0xEA, 0xD1)
                : Color.FromRgb(0xFF, 0xE1, 0xB3);

            section.AddParagraph().Format.SpaceAfter = "0.8cm";
        }

        private static void AddBillToAndInvoiceInfo(Section section, DataRow invoice)
        {
            Table table = section.AddTable();
            table.Borders.Width = 0;
            table.AddColumn("9cm");
            table.AddColumn("9cm");

            Row row = table.AddRow();

            Cell billTo = row.Cells[0];
            Paragraph billLabel = billTo.AddParagraph("BILL TO");
            billLabel.Format.Font.Size = 9;
            billLabel.Format.Font.Bold = true;
            billLabel.Format.Font.Color = BrandColor;
            billLabel.Format.SpaceAfter = "0.15cm";

            Paragraph custName = billTo.AddParagraph(SafeString(invoice, "Customer"));
            custName.Format.Font.Bold = true;
            custName.Format.Font.Size = 11;
            custName.Format.SpaceAfter = "0.1cm";

            Paragraph vessel = billTo.AddParagraph(
                "Vessel: " + SafeString(invoice, "EngineModel", "N/A"));
            vessel.Format.Font.Size = 9;
            vessel.Format.Font.Color = MidGray;

            Cell info = row.Cells[1];
            info.Format.Alignment = ParagraphAlignment.Right;

            Paragraph infoLabel = info.AddParagraph("INVOICE DETAILS");
            infoLabel.Format.Font.Size = 9;
            infoLabel.Format.Font.Bold = true;
            infoLabel.Format.Font.Color = BrandColor;
            infoLabel.Format.SpaceAfter = "0.15cm";

            DateTime invoiceDate = SafeDate(invoice, "InvoiceDate");
            AddInfoLine(info, "Invoice Date", invoiceDate.ToString("dd MMM yyyy"));
            AddInfoLine(info, "Due Date", invoiceDate.AddDays(30).ToString("dd MMM yyyy"));

            section.AddParagraph().Format.SpaceAfter = "0.8cm";
        }

        private static void AddInfoLine(Cell cell, string label, string value)
        {
            Paragraph p = cell.AddParagraph();
            p.Format.Alignment = ParagraphAlignment.Right;
            p.Format.SpaceAfter = "0.05cm";
            p.AddFormattedText(label + ":  ", TextFormat.Bold);
            p.AddText(value ?? string.Empty);
        }

        private static void AddServicesSection(Section section, DataTable services)
        {
            Paragraph heading = section.AddParagraph("SERVICES PERFORMED");
            heading.Format.Font.Size = 10;
            heading.Format.Font.Bold = true;
            heading.Format.Font.Color = BrandColor;
            heading.Format.SpaceAfter = "0.3cm";

            Table table = section.AddTable();
            table.Borders.Width = 0;
            table.AddColumn("11cm");
            table.AddColumn("3cm");
            table.AddColumn("4cm");

            Row headerRow = table.AddRow();
            headerRow.Shading.Color = LightGray;
            headerRow.Height = "0.7cm";
            headerRow.VerticalAlignment = VerticalAlignment.Center;

            AddHeaderCell(headerRow.Cells[0], "Description", ParagraphAlignment.Left);
            AddHeaderCell(headerRow.Cells[1], "Type", ParagraphAlignment.Left);
            AddHeaderCell(headerRow.Cells[2], "Amount", ParagraphAlignment.Right);

            if (services == null || services.Rows.Count == 0)
            {
                Row empty = table.AddRow();
                empty.Height = "0.7cm";
                Paragraph p = empty.Cells[0].AddParagraph("No services recorded.");
                p.Format.Font.Color = MidGray;
                p.Format.Font.Italic = true;
                return;
            }

            int i = 0;
            foreach (DataRow svc in services.Rows)
            {
                Row row = table.AddRow();
                row.Height = "1.2cm";
                row.VerticalAlignment = VerticalAlignment.Center;
                if (i % 2 == 1) row.Shading.Color = LightGray;

                Cell desc = row.Cells[0];
                desc.Format.LeftIndent = "0.2cm";

                string solved = SafeString(svc, "ProblemSolved");
                string encountered = SafeString(svc, "ProblemEncountered");

                Paragraph title = desc.AddParagraph(solved);
                title.Format.Font.Bold = true;
                title.Format.Font.Size = 10;
                title.Format.SpaceAfter = "0.05cm";

                if (!string.IsNullOrEmpty(encountered))
                {
                    Paragraph sub = desc.AddParagraph(encountered);
                    sub.Format.Font.Size = 8.5;
                    sub.Format.Font.Color = MidGray;
                }

                Cell typeCell = row.Cells[1];
                Paragraph typePara = typeCell.AddParagraph(SafeString(svc, "ServiceType"));
                typePara.Format.Font.Size = 9;
                typePara.Format.Font.Color = AccentColor;
                typePara.Format.Font.Bold = true;

                Cell priceCell = row.Cells[2];
                priceCell.Format.Alignment = ParagraphAlignment.Right;
                priceCell.Format.RightIndent = "0.2cm";
                decimal price = SafeDecimal(svc, "ServicePrice");
                Paragraph pricePara = priceCell.AddParagraph("R " + price.ToString("N2"));
                pricePara.Format.Font.Bold = true;

                i++;
            }

            section.AddParagraph().Format.SpaceAfter = "0.6cm";
        }

        private static void AddHeaderCell(Cell cell, string text, ParagraphAlignment align)
        {
            Paragraph p = cell.AddParagraph(text.ToUpperInvariant());
            p.Format.Font.Size = 8;
            p.Format.Font.Bold = true;
            p.Format.Font.Color = BrandColor;
            cell.Format.Alignment = align;
            if (align == ParagraphAlignment.Right)
                cell.Format.RightIndent = "0.2cm";
            else
                cell.Format.LeftIndent = "0.2cm";
        }

        private static void AddTotals(Section section, DataRow invoice)
        {
            Table table = section.AddTable();
            table.Borders.Width = 0;
            table.AddColumn("12cm");
            table.AddColumn("6cm");

            AddTotalsRow(table, "Subtotal", SafeDecimal(invoice, "Subtotal"), false);
            AddTotalsRow(table, "VAT", SafeDecimal(invoice, "VAT"), false);

            Row spacer = table.AddRow();
            spacer.Height = "0.3cm";

            AddTotalsRow(table, "TOTAL DUE", SafeDecimal(invoice, "Total"), true, highlight: true);
        }

        private static void AddTotalsRow(Table table, string label, decimal amount,
            bool bold, bool highlight = false)
        {
            Row row = table.AddRow();
            row.VerticalAlignment = VerticalAlignment.Center;

            if (highlight)
            {
                row.Shading.Color = BrandColor;
                row.Height = "1.0cm";
            }
            else
            {
                row.Height = "0.7cm";
            }

            Cell labelCell = row.Cells[0];
            labelCell.Format.Alignment = ParagraphAlignment.Right;
            labelCell.Format.RightIndent = "0.4cm";

            Paragraph lp = labelCell.AddParagraph(label);
            lp.Format.Font.Bold = bold;
            lp.Format.Font.Size = bold ? 12 : 10;
            lp.Format.Font.Color = highlight ? Colors.White : TextColor;

            Cell amountCell = row.Cells[1];
            amountCell.Format.Alignment = ParagraphAlignment.Right;
            amountCell.Format.RightIndent = "0.6cm";

            Paragraph ap = amountCell.AddParagraph("R " + amount.ToString("N2"));
            ap.Format.Font.Bold = bold;
            ap.Format.Font.Size = bold ? 12 : 10;
            ap.Format.Font.Color = highlight ? Colors.White : TextColor;
        }

        private static void AddFooter(Section section)
        {
            Paragraph rule = section.AddParagraph();
            rule.Format.SpaceBefore = "1.2cm";
            rule.Format.SpaceAfter = "0.25cm";
            rule.Format.Borders.Top.Width = 0.75;
            rule.Format.Borders.Top.Color = AccentColor;

            Paragraph footer = section.AddParagraph();
            footer.Format.Alignment = ParagraphAlignment.Center;
            footer.Format.Font.Size = 9;
            footer.Format.Font.Color = MidGray;
            footer.AddText("Thank you for choosing MarineCore. We appreciate your business.");
        }

        private static string SafeString(DataRow row, string column, string fallback = "")
        {
            if (row == null || !row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return fallback;
            return row[column].ToString();
        }

        private static decimal SafeDecimal(DataRow row, string column)
        {
            if (row == null || !row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return 0m;
            decimal value;
            return decimal.TryParse(row[column].ToString(), out value) ? value : 0m;
        }

        private static DateTime SafeDate(DataRow row, string column)
        {
            if (row == null || !row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return DateTime.Today;
            DateTime value;
            return DateTime.TryParse(row[column].ToString(), out value) ? value : DateTime.Today;
        }
    }
}