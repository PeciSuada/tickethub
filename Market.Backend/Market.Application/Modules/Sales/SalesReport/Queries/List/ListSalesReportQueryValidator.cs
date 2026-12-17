namespace Market.Application.Modules.Sales.SalesReport.Queries.List;

public sealed class ListSalesReportQueryValidator : AbstractValidator<ListSalesReportQuery>
{
    public ListSalesReportQueryValidator()
    {
        RuleFor(x => x.To)
            .GreaterThanOrEqualTo(x => x.From)
            .When(x => x.From is not null && x.To is not null)
            .WithMessage("Datum \"do\" ne smije biti prije datuma \"od\".");

        RuleFor(x => x.Search).MaximumLength(150);
    }
}