using System.Net;
using System.Net.Http.Json;

namespace ReservationApp.Api.IntegrationTests;

public sealed class ReservationEndpointsTests : IClassFixture<ReservationApiFactory>
{
    private readonly HttpClient _client;

    public ReservationEndpointsTests(ReservationApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateReservation_ReturnsCreated()
    {
        var response = await _client.PostAsJsonAsync("/reservations", BuildRequest("Create Client"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateReservation_DuplicateBusinessKey_ReturnsConflict()
    {
        await _client.PostAsJsonAsync("/reservations", BuildRequest("Duplicate Client"));

        var response = await _client.PostAsJsonAsync("/reservations", BuildRequest("Duplicate Client"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateReservation_DuplicatePayload_ReturnsConflict()
    {
        var payload = BuildRequest("Idempotency Client");
        await _client.PostAsJsonAsync("/reservations", payload);

        var response = await _client.PostAsJsonAsync("/reservations", payload);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task ConfirmReservation_ReturnsOk()
    {
        var createResponse = await _client.PostAsJsonAsync("/reservations", BuildRequest("Confirm Client"));
        var created = await createResponse.Content.ReadFromJsonAsync<ReservationResponse>();

        var response = await _client.PatchAsync($"/reservations/{created!.Id}/confirm", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetReservationById_WhenNotFound_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"/reservations/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static object BuildRequest(string customerName = "Juan Pérez") => new
    {
        customerName,
        origin = "Bogotá",
        destination = "Aeropuerto El Dorado",
        date = DateTime.UtcNow.AddDays(2),
        passengers = 3,
        serviceType = "standard"
    };

    private sealed record ReservationResponse(Guid Id);
}
