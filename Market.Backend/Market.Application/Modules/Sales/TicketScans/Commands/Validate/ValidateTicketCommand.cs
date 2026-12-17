namespace Market.Application.Modules.Sales.TicketScans.Commands.Validate;

public sealed class ValidateTicketCommand : IRequest<ValidateTicketResultDto>
{
    /// <summary>The code from the QR code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>The event that is being controlled at this entrance.</summary>
    public int EventId { get; set; }
}