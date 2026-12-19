using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ECommerceApi.Tests;

public sealed class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Products_are_listed()
    {
        var products = await _client.GetFromJsonAsync<JsonElement[]>("/products");

        Assert.NotNull(products);
        Assert.Contains(products, p => p.GetProperty("name").GetString() == "Laptop");
    }

    [Fact]
    public async Task Placing_an_order_reduces_stock_and_calculates_total()
    {
        var product = await CreateProductAsync(price: 250, stock: 10);
        var user = await CreateUserAsync();

        var response = await _client.PostAsJsonAsync("/orders", new { userId = user, productId = product, quantity = 4 });
        var order = await response.Content.ReadFromJsonAsync<JsonElement>();
        var updated = await _client.GetFromJsonAsync<JsonElement>($"/products/{product}");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(1000m, order.GetProperty("totalPrice").GetDecimal());
        Assert.Equal(6, updated.GetProperty("stock").GetInt32());
    }

    [Fact]
    public async Task Ordering_more_than_stock_returns_400()
    {
        var product = await CreateProductAsync(price: 10, stock: 1);
        var user = await CreateUserAsync();

        var response = await _client.PostAsJsonAsync("/orders", new { userId = user, productId = product, quantity = 5 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_user_returns_404()
    {
        var response = await _client.GetAsync("/orders/user/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Invalid_email_is_rejected()
    {
        var response = await _client.PostAsJsonAsync("/users", new { name = "x", email = "not-an-email" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<int> CreateProductAsync(decimal price, int stock)
    {
        var response = await _client.PostAsJsonAsync("/products", new { name = $"Test {Guid.NewGuid():N}", price, stock });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
    }

    private async Task<int> CreateUserAsync()
    {
        var response = await _client.PostAsJsonAsync("/users", new { name = "Test", email = $"{Guid.NewGuid():N}@example.com" });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
    }
}
