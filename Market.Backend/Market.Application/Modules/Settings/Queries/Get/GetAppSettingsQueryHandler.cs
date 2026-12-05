namespace Market.Application.Modules.Settings.Queries.Get;

public sealed class GetAppSettingsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetAppSettingsQuery, GetAppSettingsQueryDto>
{
    public async Task<GetAppSettingsQueryDto> Handle(GetAppSettingsQuery request, CancellationToken ct)
    {
        var settings = await AppSettingsReader.GetAsync(ctx, ct);

        return new GetAppSettingsQueryDto
        {
            ReservationDurationMinutes = settings.ReservationDurationMinutes,
            RefundDeadlineDays = settings.RefundDeadlineDays,
            MaxSeatsPerReservation = settings.MaxSeatsPerReservation,
            BaseCurrency = settings.BaseCurrency
        };
    }
}