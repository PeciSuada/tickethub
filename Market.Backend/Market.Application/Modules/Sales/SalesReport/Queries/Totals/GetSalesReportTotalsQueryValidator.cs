namespace Market.Application.Modules.Sales.SalesReport.Queries.Totals;

public sealed class GetSalesReportTotalsQueryValidator : AbstractValidator<GetSalesReportTotalsQuery>
{
    public GetSalesReportTotalsQueryValidator()
    {
        RuleFor(x => x.To)
            .GreaterThanOrEqualTo(x => x.From)
            .When(x => x.From is not null && x.To is not null)
            .WithMessage("Datum \"do\" ne smije biti prije datuma \"od\".");

        RuleFor(x => x.Search).MaximumLength(150);
    }
}