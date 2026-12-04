namespace Market.Application.Modules.Catalog.Events.Queries.GetPublicDetails;

public sealed class GetPublicEventDetailsQueryValidator : AbstractValidator<GetPublicEventDetailsQuery>
{
    public GetPublicEventDetailsQueryValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}