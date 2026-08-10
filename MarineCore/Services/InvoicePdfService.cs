using System.IO;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using MarineCore.Models;

namespace MarineCore.Services
{
    /// <summary>
    /// Generates a PDF version of an invoice using PdfSharp + MigraDoc (MIT licensed -
    /// install via NuGet: PdfSharp, MigraDoc.DocumentObjectModel, MigraDoc.Rendering).
    ///
    /// NOTE: only renders the summary data currently modelled (subtotal/VAT/total,
    /// date, reference, which engine/service). A full itemised breakdown (parts used,
    /// labour hours, service notes) needs data from ServiceDocket/PartUsed/Part, which
    /// aren't built yet (Andile's/Aziswa's use cases). Extend AddLineItems-style logic
    /// here once those exist, rather than rewriting this class.
    /// </summary>
    public static class InvoicePdfService
    {
        public static byte[] GenerateInvoicePdf(Invoice invoice, Customer customer, Engine engine, Service service)
        {
            Document document = new Document();
            document.Info.Title = "Invoice " + invoice.JobNumberReference;

            Section section = document.AddSection();
            section.PageSetup.TopMargin = "2cm";
            section.PageSetup.LeftMargin = "2cm";
            section.PageSetup.RightMargin = "2cm";

            AddHeader(section, invoice);
            AddBillToAndInvoiceInfo(section, invoice, customer);
            AddEngineAndServiceInfo(section, engine, service);
            AddTotalsTable(section, invoice);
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

        private static void AddHeader(Section section, Invoice invoice)
        {
            Paragraph title = section.AddParagraph(
                string.IsNullOrEmpty(invoice.WorkshopName) ? "MarineCore" : invoice.WorkshopName);
            title.Format.Font.Size = 20;
            title.Format.Font.Bold = true;
            title.Format.SpaceAfter = "0.2cm";

            Paragraph subtitle = section.AddParagraph("INVOICE");
            subtitle.Format.Font.Size = 14;
            subtitle.Format.Font.Color = Colors.Gray;
            subtitle.Format.SpaceAfter = "0.7cm";
        }

        private static void AddBillToAndInvoiceInfo(Section section, Invoice invoice, Customer customer)
        {
            Table headerTable = section.AddTable();
            headerTable.Borders.Width = 0;
            headerTable.AddColumn("9cm");
            headerTable.AddColumn("8cm");

            Row row = headerTable.AddRow();

            Cell billToCell = row.Cells[0];
            billToCell.AddParagraph("Bill To").Format.Font.Bold = true;
            if (customer != null)
            {
                billToCell.AddParagraph(customer.CustomerFname + " " + customer.CustomerLname);
                if (!string.IsNullOrEmpty(customer.PhysicalAddress))
                {
                    billToCell.AddParagraph(customer.PhysicalAddress);
                }
                if (!string.IsNullOrEmpty(customer.EmailAddress))
                {
                    billToCell.AddParagraph(customer.EmailAddress);
                }
            }

            Cell invoiceInfoCell = row.Cells[1];
            invoiceInfoCell.AddParagraph("Invoice Details").Format.Font.Bold = true;
            invoiceInfoCell.AddParagraph("Reference: " + invoice.JobNumberReference);
            invoiceInfoCell.AddParagraph("Date: " + invoice.InvoiceDate.ToString("dd MMM yyyy"));
            invoiceInfoCell.AddParagraph("Status: " + (invoice.IsPayed ? "Paid" : "Unpaid"));

            section.AddParagraph().Format.SpaceAfter = "0.5cm";
        }

        private static void AddEngineAndServiceInfo(Section section, Engine engine, Service service)
        {
            if (engine != null)
            {
                Paragraph enginePara = section.AddParagraph();
                enginePara.AddFormattedText("Engine: ", TextFormat.Bold);
                enginePara.AddText(engine.ModelNo + " (Serial: " + engine.EngineSerialNo + ")");
            }

            if (service != null && !string.IsNullOrEmpty(service.TypeOfService))
            {
                Paragraph servicePara = section.AddParagraph();
                servicePara.AddFormattedText("Service: ", TextFormat.Bold);
                servicePara.AddText(service.TypeOfService);
            }

            section.AddParagraph().Format.SpaceAfter = "0.5cm";
        }

        private static void AddTotalsTable(Section section, Invoice invoice)
        {
            Table totalsTable = section.AddTable();
            totalsTable.Borders.Width = 0.25;
            totalsTable.AddColumn("12cm");
            totalsTable.AddColumn("5cm");

            AddTotalsRow(totalsTable, "Subtotal", invoice.SubTotal, false);
            AddTotalsRow(totalsTable, "VAT", invoice.VAT, false);
            AddTotalsRow(totalsTable, "Total Amount", invoice.TotalAmount, true);
        }

        private static void AddTotalsRow(Table table, string label, decimal amount, bool bold)
        {
            Row row = table.AddRow();

            Cell labelCell = row.Cells[0];
            labelCell.AddParagraph(label).Format.Font.Bold = bold;
            labelCell.Format.Alignment = ParagraphAlignment.Right;

            Cell amountCell = row.Cells[1];
            Paragraph amountPara = amountCell.AddParagraph("R " + amount.ToString("0.00"));
            amountPara.Format.Font.Bold = bold;
            amountCell.Format.Alignment = ParagraphAlignment.Right;
        }

        private static void AddFooter(Section section)
        {
            Paragraph footer = section.AddParagraph();
            footer.Format.SpaceBefore = "1cm";
            footer.Format.Alignment = ParagraphAlignment.Center;
            footer.Format.Font.Size = 9;
            footer.Format.Font.Color = Colors.Gray;
            footer.AddText("Thank you for your business - The Seagull Clinic & Sanctuary");
        }
    }
}
