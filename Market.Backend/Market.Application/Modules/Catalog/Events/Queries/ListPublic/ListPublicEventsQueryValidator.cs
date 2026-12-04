namespace Market.Application.Modules.Catalog.Events.Queries.ListPublic;

public sealed class ListPublicEventsQueryValidator : AbstractValidator<ListPublicEventsQuery>
{
    public const int SearchMaxLength = 100;

    public ListPublicEventsQueryValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(SearchMaxLength).WithMessage($"Pretraga mo\u017ee imati najvi\u0161e {SearchMaxLength} znakova.");

        RuleFor(x => x.EventCategoryId)
            .GreaterThan(0).When(x => x.EventCategoryId is not null);

        RuleFor(x => x.CityId)
            .GreaterThan(0).When(x => x.CityId is not null);

        RuleFor(x => x.To)
            .Must((query, to) => query.From is null || to is null || to > query.From)
            .WithMessage("Datum \"do\" mora biti poslije datuma \"od\".");
    }
}