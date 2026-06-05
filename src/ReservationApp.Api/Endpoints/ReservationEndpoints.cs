using ReservationApp.Api.Contracts;
using ReservationApp.Application.Reservations.Cancel;
using ReservationApp.Application.Reservations.Confirm;
using ReservationApp.Application.Reservations.Create;
using ReservationApp.Application.Reservations.GetAll;
using ReservationApp.Application.Reservations.GetById;
using ReservationApp.Application.Reservations.Mappings;

namespace ReservationApp.Api.Endpoints;

public static class ReservationEndpoints
{
    public static IEndpointRouteBuilder MapReservationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/reservations").WithTags("Reservations");

        group.MapPost("/", CreateReservation)
            .WithName("CreateReservation")
            .Produces(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status409Conflict);

        group.MapGet("/", GetReservations)
            .WithName("GetReservations");

        group.MapGet("/{id:guid}", GetReservationById)
            .WithName("GetReservationById")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPatch("/{id:guid}/confirm", ConfirmReservation)
            .WithName("ConfirmReservation")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status409Conflict);

        group.MapPatch("/{id:guid}/cancel", CancelReservation)
            .WithName("CancelReservation")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status409Conflict);

        return app;
    }

    private static async Task<IResult> CreateReservation(
        CreateReservationRequest request,
        CreateReservationHandler handler,
        CancellationToken cancellationToken)
    {
        var command = new CreateReservationCommand(
            request.CustomerName,
            request.Origin,
            request.Destination,
            request.Date,
            request.Passengers,
            ReservationMapper.ParseServiceType(request.ServiceType));

        var result = await handler.HandleAsync(command, cancellationToken);
        return Results.Created($"/reservations/{result.Id}", result);
    }

    private static async Task<IResult> GetReservations(
        GetReservationsHandler handler,
        CancellationToken cancellationToken)
    {
        var results = await handler.HandleAsync(cancellationToken);
        return Results.Ok(results);
    }

    private static async Task<IResult> GetReservationById(
        Guid id,
        GetReservationByIdHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id, cancellationToken);
        return Results.Ok(result);
    }

    private static async Task<IResult> ConfirmReservation(
        Guid id,
        ConfirmReservationHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id, cancellationToken);
        return Results.Ok(result);
    }

    private static async Task<IResult> CancelReservation(
        Guid id,
        CancelReservationHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(id, cancellationToken);
        return Results.Ok(result);
    }
}
