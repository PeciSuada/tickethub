using System.Globalization;
using System.Text;

namespace Market.Application.Modules.Sales.SalesReport.Queries.Export;

public sealed class ExportSalesReportQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ExportSalesReportQuery, SalesReportFileDto>
{
    /// <summary>A report that is bigger than this is cut (the filter should be narrowed).</summary>
    private const int MaxRows = 10000;

    public async Task<SalesReportFileDto> Handle(ExportSalesReportQuery request, CancellationToken ct)
    {
        var payments = await SalesReportQueries.FilteredPaymentsAsync(ctx, currentUser, request.From, request.To, request.Search, ct);

        var rows = await SalesReportQueries.GroupByEvent(payments).Take(MaxRows).ToListAsync(ct);

        // Semicolon as the separator and a decimal comma: Excel with the Bosnian settings opens it in columns.
        var sb = new StringBuilder();
        sb.AppendLine("Dogadjaj;Pocetak;Organizator;Narudzbe;Prodane karte;Vracene karte;Bruto KM;Vraceno KM;Neto KM");

        foreach (var r in rows)
        {
            sb.Append(Csv(r.Title)).Append(';')
              .Append(r.StartsAtUtc.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)).Append(';')
              .Append(Csv(r.OrganizerName)).Append(';')
              .Append(r.Orders).Append(';')
              .Append(r.TicketsSold).Append(';')
              .Append(r.TicketsRefunded).Append(';')
              .Append(Money(r.GrossBase)).Append(';')
              .Append(Money(r.RefundedBase)).Append(';')
              .Append(Money(r.NetBase)).AppendLine();
        }

        // UTF-8 with the BOM, so Excel shows the diacritics correctly
        var preamble = new UTF8Encoding(true).GetPreamble();
        var body = Encoding.UTF8.GetBytes(sb.ToString());

        return new SalesReportFileDto
        {
            FileName = $"sales-report-{DateTime.UtcNow:yyyyMMdd-HHmm}.csv",
            Content = [.. preamble, .. body]
        };
    }

    private static string Money(decimal value) =>
        value.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');

    /// <summary>
    /// Quotes a text for CSV. A text that starts with = + - or @ would be read by Excel as a formula, so it gets an apostrophe.
    /// </summary>
    private static string Csv(string text)
    {
        if (text.Length > 0 && "=+-@".Contains(text[0]))
            text = "'" + text;

        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
}