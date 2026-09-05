using Microsoft.Maui.Controls.PlatformConfiguration.GTKSpecific;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PhoneInvoiceGen.Backend.Saving;
using System;
using System.Collections.Generic;
using Cell = MigraDoc.DocumentObjectModel.Tables.Cell;
using Colors = MigraDoc.DocumentObjectModel.Colors;

namespace PhoneInvoiceGen.Backend;

public static class PDFCreator
{
    static Unit BorderWidth => Unit.FromPoint(0.1);

    public static string Create(Invoice invoice)
    {
        // Create Document
        Document document = new();
        Section section = document.AddSection();

        PageSetup pageSetup = section.PageSetup;
        pageSetup = PageSetup.DefaultPageSetup.Clone();
        Unit usableWidth = pageSetup.PageWidth - pageSetup.LeftMargin - pageSetup.RightMargin;

        // Layout
        TopTable(invoice, section, usableWidth);
        MiddleTable(invoice, section, usableWidth);
        section.AddParagraph();
        MiddleTableTotals(invoice, section, usableWidth);
        BottomTable(invoice, section, usableWidth);


        // Save the document...
        string path = LocalStorage.InvoicePath(invoice);

        PdfDocumentRenderer pdfRenderer = new();
        pdfRenderer.Document = document;
        pdfRenderer.RenderDocument();
        pdfRenderer.Save(path);

        return path;
    }

    private static void BottomTable(Invoice invoice, Section section, Unit usableWidth)
    {
        Table table = section.AddTable();
        table.Borders.ClearAll();
        table.AddColumn(usableWidth / 5);
        table.AddColumn(usableWidth - (usableWidth / 5));

        Row r1 = table.AddRow();
        r1.Cells[0].MergeRight = 1;
        r1.Cells[0].AddParagraph("Direct Debit to :").Format.Font.Bold = true;

        Row r2 = table.AddRow();
        r2.TopPadding = Unit.FromPoint(5);
        r2.Cells[0].AddParagraph("BSB :");
        r2.Cells[1].AddParagraph(invoice.Profile.BSB);

        Row r3 = table.AddRow();
        r3.Cells[0].AddParagraph("Account no. :");
        r3.Cells[1].AddParagraph(invoice.Profile.ACC);

        Row r4 = table.AddRow();
        r4.Cells[0].AddParagraph("Account Name :");
        r4.Cells[1].AddParagraph(invoice.Profile.ACC_Name);

        Row r5 = table.AddRow();
        r5.TopPadding = Unit.FromPoint(10);
        r5.Cells[0].AddParagraph("ABN :").Format.Font.Bold = true;
        r5.Cells[1].AddParagraph(invoice.Profile.ABN);

        Row r6 = table.AddRow();
        r6.TopPadding = Unit.FromPoint(30);
        r6.Cells[0].MergeRight = 1;
        r6.Cells[0].Format.Alignment = ParagraphAlignment.Center;
        r6.Cells[0].AddParagraph($"Please email remittance advice to : {invoice.Profile.Email}");

        Row r7 = table.AddRow();
        r7.TopPadding = Unit.FromPoint(10);
        r7.Cells[0].MergeRight = 1;
        r7.Cells[0].Format.Alignment = ParagraphAlignment.Center;
        r7.Cells[0].AddParagraph("THANK YOU FOR YOUR BUSINESS!").Format.Font.Bold = true;
    }

    private static void MiddleTableTotals(Invoice invoice, Section section, Unit usableWidth)
    {
        Table table = section.AddTable();
        table.Borders.ClearAll();
        table.BottomPadding = Unit.FromPoint(6);
        table.TopPadding = Unit.FromPoint(6);

        var descCol = table.AddColumn(usableWidth / 2);
        var unitsCol = table.AddColumn(usableWidth / 6);
        var rateCol = table.AddColumn(usableWidth / 6);
        var amountCol = table.AddColumn(usableWidth / 6);

        unitsCol.Format.Alignment = ParagraphAlignment.Right;
        rateCol.Format.Alignment = ParagraphAlignment.Right;

        amountCol.Format.Alignment = ParagraphAlignment.Right;
        amountCol.Shading.Color = Colors.LightGray;
        amountCol.Borders.Width = BorderWidth;

        Section_Table_Totals(invoice, table, usableWidth);
    }

    private static void TopTable(Invoice invoice, Section section, Unit usableWidth)
    {
        Table table = section.AddTable();
        table.Borders.ClearAll();

        table.AddColumn(usableWidth / 2);
        table.AddColumn(usableWidth / 6);
        table.AddColumn(usableWidth / 6);
        table.AddColumn(usableWidth / 6);

        Section1(invoice, table);
        Section2(invoice, table);
        Section3(invoice, table);
    }

    private static void MiddleTable(Invoice invoice, Section section, Unit usableWidth)
    {
        Table table = section.AddTable();
        table.Borders.ClearAll();
        table.BottomPadding = Unit.FromPoint(6);
        table.TopPadding = Unit.FromPoint(6);

        var descCol = table.AddColumn(usableWidth / 2);
        var unitsCol = table.AddColumn(usableWidth / 6);
        var rateCol = table.AddColumn(usableWidth / 6);
        var amountCol = table.AddColumn(usableWidth / 6);


        descCol.Borders.Left.Width = BorderWidth;

        unitsCol.Format.Alignment = ParagraphAlignment.Right;
        unitsCol.Borders.Left.Width = BorderWidth;

        rateCol.Format.Alignment = ParagraphAlignment.Right;
        rateCol.Borders.Left.Width = BorderWidth;

        amountCol.Format.Alignment = ParagraphAlignment.Right;
        amountCol.Shading.Color = Colors.LightGray;
        amountCol.Borders.Width = BorderWidth;

        Section_Table_Headers(table);
        Section_Table_Content(invoice, table, usableWidth);
    }

    private static void Section_Table_Content(Invoice invoice, Table MiddleTable, Unit usableWidth)
    {
        for (int i = 0; i < invoice.Bills.Count; i++)
        {
            Item.Bill item = invoice.Bills[i];

            Row l1 = MiddleTable.AddRow();
            if (i % 2 == 0) l1.Shading.Color = Colors.LightGray;

            l1.Cells[0].AddParagraph(item.Memo);
            l1.Cells[1].AddParagraph(item.Units.ToString("G"));

            RenderDollarLeft(l1.Cells[2], usableWidth, item.Item.Rate);
            RenderDollarLeft(l1.Cells[3], usableWidth, item.SubTotal);

            if (i == invoice.Bills.Count - 1)
                l1.Borders.Bottom.Width = BorderWidth;
        }
    }

    private static void Section_Table_Totals(Invoice invoice, Table table, Unit usableWidth)
    {
        Row l1 = table.AddRow();
        var p1 = l1.Cells[2].AddParagraph("SUBTOTAL");
        //p1.Format.Alignment = ParagraphAlignment.Center;
        RenderDollarLeft(l1.Cells[3], usableWidth, invoice.SubTotal());
        l1.Cells[3].Borders.Width = BorderWidth;

        // ---------------- //

        Row l2 = table.AddRow();
        var p2 = l2.Cells[2].AddParagraph("GST");
        //p2.Format.Alignment = ParagraphAlignment.Center;
        RenderDollarLeft(l2.Cells[3], usableWidth, invoice.GST());
        l2.Cells[3].Borders.Width = BorderWidth;

        // ---------------- //

        Row l3 = table.AddRow();
        var p3 = l3.Cells[2].AddParagraph("TOTAL");
        //.Format.Alignment = ParagraphAlignment.Center;
        RenderDollarLeft(l3.Cells[3], usableWidth, invoice.Total());
        l3.Cells[3].Borders.Width = BorderWidth;
    }

    private static void Section_Table_Headers(Table table)
    {
        Row l1 = table.AddRow();
        l1.Format.Alignment = ParagraphAlignment.Center;
        l1.Borders.Width = BorderWidth;

        l1.Cells[0].AddParagraph("DESCRIPTION").Format.Font.Bold = true;
        l1.Cells[1].AddParagraph("HOURS/KMS").Format.Font.Bold = true;
        l1.Cells[2].AddParagraph("RATE").Format.Font.Bold = true;
        l1.Cells[3].AddParagraph("AMOUNT").Format.Font.Bold = true;
        l1.Cells[3].Shading.Color = Colors.White;
    }

    private static void Section3(Invoice invoice, Table table)
    {
        Row topRow = table.AddRow();
        topRow.TopPadding = Unit.FromPoint(16);

        var p1 = topRow.Cells[0].AddParagraph("BILL TO :");
        p1.Format.Font.Bold = true;
        p1.Format.Font.Size = Unit.FromPoint(12);

        table.AddRow().Cells[0].AddParagraph(invoice.Client.Company);

        Row bottomRow = table.AddRow();
        bottomRow.Cells[0].AddParagraph(invoice.Client.Email);
        bottomRow.BottomPadding = Unit.FromPoint(24);
    }

    private static void Section1(Invoice invoice, Table table)
    {
        Row l1 = table.AddRow();
        var p1 = l1.Cells[0].AddParagraph(invoice.Profile.Name);
        p1.Format.Font.Bold = false;
        p1.Format.Font.Size = Unit.FromPoint(14);
        var p2 = l1.Cells[3].AddParagraph("INVOICE");
        l1.Cells[3].Format.Alignment = ParagraphAlignment.Right;
        p2.Format.Font.Bold = false;
        p2.Format.Font.Size = Unit.FromPoint(20);
        l1.BottomPadding = Unit.FromPoint(16);
    }

    private static void Section2(Invoice invoice, Table table)
    {
        Row l1 = table.AddRow();
        l1.Cells[0].AddParagraph(invoice.Profile.Street);
        l1.Cells[2].AddParagraph("DATE :").Format.Font.Bold = true;
        l1.Cells[3].AddParagraph(invoice.Created.Date.ToString("dd/MM/yyyy"));

        Row l2 = table.AddRow();
        l2.Cells[0].AddParagraph($"{invoice.Profile.City}, {invoice.Profile.State} {invoice.Profile.Postcode:0000}");
        l2.Cells[2].AddParagraph("INVOICE #:").Format.Font.Bold = true;
        l2.Cells[3].AddParagraph(invoice.Number);

        Row l3 = table.AddRow();
        l3.Cells[0].AddParagraph(invoice.Profile.Mobile);
        l3.Cells[2].AddParagraph("FOR :").Format.Font.Bold = true;
        l3.Cells[3].AddParagraph(invoice.Purpose);
    }



    private static void RenderDollarLeft(Cell cell, Unit usableWidth, decimal itemAmount)
    {
        Table amount = cell.Elements.AddTable();
        amount.AddColumn((usableWidth / 6) / 8).Format.Alignment = ParagraphAlignment.Left;

        Column right = amount.AddColumn(((usableWidth / 6) / 8) * 7);
        right.Format.Alignment = ParagraphAlignment.Right;
        right.RightPadding = right.RightPadding + Unit.FromPoint(6.5);

        var row = amount.AddRow();

        row.Cells[0].AddParagraph("$");
        var p = row.Cells[1].AddParagraph();
        switch (itemAmount == 0)
        {
            case false: p.AddText(itemAmount.ToString("N")); break;
            default: p.AddText("-"); break;
        }
    }
}

