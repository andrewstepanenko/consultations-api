using MiniProject.Api.Contracts;
using MiniProject.Api.Services;
using MiniProject.Domain;

namespace MiniProject.Api.Endpoints;

public static class ConsultationEndpoints
{
    public static void MapConsultations(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/consultations");

        group.MapGet("/", async (string? status, ConsultationService service, CancellationToken ct) =>
        {
            var items = await service.GetAllAsync(ParseStatus(status), ct);
            return Results.Ok(items.Select(ConsultationResponse.From));
        });

        group.MapGet("/{id:guid}", async (Guid id, ConsultationService service, CancellationToken ct) =>
        {
            var item = await service.GetAsync(id, ct);
            return item is null ? ConsultationNotFound(id) : Results.Ok(ConsultationResponse.From(item));
        });

        group.MapPost("/", async (CreateConsultationRequest request, ConsultationService service, CancellationToken ct) =>
        {
            var item = await service.CreateAsync(request, ct);
            return Results.Created($"/consultations/{item.Id}", ConsultationResponse.From(item));
        });

        group.MapPost("/{id:guid}/bookings",
            async (Guid id, CreateBookingRequest request, ConsultationService service, CancellationToken ct) =>
            {
                var booking = await service.BookAsync(id, request, ct);
                return booking is null
                    ? ConsultationNotFound(id)
                    : Results.Created($"/consultations/{id}", BookingResponse.From(booking));
            });

        group.MapPost("/{id:guid}/close", async (Guid id, ConsultationService service, CancellationToken ct) =>
        {
            var item = await service.CloseAsync(id, ct);
            return item is null ? ConsultationNotFound(id) : Results.Ok(ConsultationResponse.From(item));
        });
    }

    private static IResult ConsultationNotFound(Guid id) =>
        Results.Problem($"Консультацію {id} не знайдено.", statusCode: StatusCodes.Status404NotFound);

    private static ConsultationStatus? ParseStatus(string? status) => status?.ToLowerInvariant() switch
    {
        null or "" => null,
        "open" => ConsultationStatus.Open,
        "closed" => ConsultationStatus.Closed,
        _ => throw new DomainValidationException("Параметр status: допустимі значення open або closed.")
    };
}
