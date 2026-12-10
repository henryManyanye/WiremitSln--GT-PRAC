using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Wiremit.Models;
using Wiremit.Services;

public class TestTransfersController : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public TestTransfersController(WebApplicationFactory<Program> factory)
    {
        _factory = factory;

        TransferService transferService = new TransferService();
        transferService.initialiaseDatabase();
    }

    [Fact]
    public async Task GetHealth_ReturnsOkResult()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/Wiremit/health");

        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Transfer_ReturnsInvalidRequestResult()
    {
        // TransferService transferService = new TransferService();
        // transferService.initialiaseDatabase();

        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/Wiremit/transfers",
            new Transfer
            {
                customerId = 1,
                recipientId = 1,
                amount = 5000,
            }
        );

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task TestCalculateFee()
    {
        TransferService transferService = new TransferService();

        Assert.Equal(2.00m, transferService.calculateFee(10m));
        Assert.Equal(2.00m, transferService.calculateFee(50m));
        Assert.Equal(2.00m, transferService.calculateFee(66.67m));
        Assert.Equal(3.00m, transferService.calculateFee(100m));
        Assert.Equal(30.00m, transferService.calculateFee(1000m));
    }
}
