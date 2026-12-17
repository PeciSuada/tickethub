namespace Market.Application.Modules.Sales.SalesReport.Queries.Export;

public sealed class ExportSalesReportQueryValidator : AbstractValidator<ExportSalesReportQuery>
{
    public ExportSalesReportQueryValidator()
    {
        RuleFor(x => x.To)
            .GreaterThanOrEqualTo(x => x.From)
            .When(x => x.From is not null && x.To is not null)
            .WithMessage("Datum \"do\" ne smije biti prije datuma \"od\".");

        RuleFor(x => x.Search).MaximumLength(150);
    }
}