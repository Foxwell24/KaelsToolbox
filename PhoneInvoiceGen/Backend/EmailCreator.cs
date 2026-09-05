using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneInvoiceGen.Backend;

public static class EmailCreator
{
    public static async Task SendEmail(Invoice invoice)
    {
        if (Email.Default.IsComposeSupported is false) return;

        EmailMessage email = new()
        {
            Subject = $"Invoice for {invoice.Date:dd/MM/yyyy}",
            Body = $"Hi {invoice.Client.Name.Split(' ')[0]}\n\nHere is the invoice for {invoice.Date:dd/MM/yyyy}, please let me know if you find any issues.\n\nCheers, {invoice.Profile.Name.Split(' ')[0]}",
            BodyFormat = EmailBodyFormat.PlainText,
            To = [invoice.Client.Email],
            Cc = [],
            Attachments = [new(PDFCreator.Create(invoice))],
        };

        await Email.Default.ComposeAsync(email);
    }
}
