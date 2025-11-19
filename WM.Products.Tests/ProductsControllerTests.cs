using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shouldly;
using WM.Products;
using WM.Products.Data;
using WM.Products.Models;
using WM.Products.Models.Requests;
using WM.Products.Services;
using Xunit;

namespace WM.Products.Tests;

public sealed class ProductsControllerTests : IClassFixture<ProductsApiFactory>, IDisposable
{
    private static readonly List<Product> SeedProducts = ProductStore.Products
        .Select(CloneProduct)
        .ToList();

    private readonly ProductsApiFactory _factory;
    private readonly HttpClient _client;

    public ProductsControllerTests(ProductsApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        ResetProductStore();
        _factory.ResetNotifications();
    }

    public void Dispose()
    {
        ResetProductStore();
        _factory.ResetNotifications();
    }

    [Fact]
    public async Task GetAll_WithMatchingTitle_ReturnsFilteredProducts()
    {
        var matching = CreateProduct("sku-1", title: "Alpha Home Coverage");
        var other = CreateProduct("sku-2", title: "Beta Plan");
        ResetProductStore(matching, other);

        var response = await _client.GetAsync("/Products?title=Alpha");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var payload = await DeserializeAsync<List<Product>>(response);
        payload.Select(p => p.SKU).ShouldBe(new[] { matching.SKU });
    }

    [Fact]
    public async Task GetOne_WhenProductExists_ReturnsOk()
    {
        var existing = CreateProduct("sku-lookup");
        ResetProductStore(existing);

        var response = await _client.GetAsync($"/Products/{existing.SKU}");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var payload = await DeserializeAsync<Product>(response);
        payload.SKU.ShouldBe(existing.SKU);
    }

    [Fact]
    public async Task GetOne_WhenProductMissing_ReturnsNotFound()
    {
        ResetProductStore();

        var response = await _client.GetAsync("/Products/missing-sku");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var message = await ReadMessageAsync(response);
        message.ShouldBe("Product does not exist.");
    }

    [Fact]
    public async Task Create_WhenSkuAlreadyExists_ReturnsConflict()
    {
        var existing = CreateProduct("duplicate");
        ResetProductStore(existing);

        var response = await _client.PostAsJsonAsync("/Products", existing);

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var message = await ReadMessageAsync(response);
        message.ShouldBe($"A product with SKU '{existing.SKU}' already exists.");
    }

    [Fact]
    public async Task Create_WhenBuyerMissing_ReturnsNotFound()
    {
        ResetProductStore();
        var newProduct = CreateProduct("sku-9", buyerId: "missing-buyer");

        var response = await _client.PostAsJsonAsync("/Products", newProduct);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var message = await ReadMessageAsync(response);
        message.ShouldBe($"Buyer with ID '{newProduct.BuyerId}' does not exist.");
    }

    [Fact]
    public async Task Create_WhenValid_AddsProductAndReturnsCreated()
    {
        ResetProductStore();
        var newProduct = CreateProduct("new-sku", buyerId: BuyerStore.Buyers.First().Id);

        var response = await _client.PostAsJsonAsync("/Products", newProduct);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        response.Headers.Location.ShouldNotBeNull();
        response.Headers.Location!.AbsolutePath.ShouldBe($"/Products/{newProduct.SKU}");
        var payload = await DeserializeAsync<Product>(response);
        payload.SKU.ShouldBe(newProduct.SKU);

        var getResponse = await _client.GetAsync($"/Products/{newProduct.SKU}");
        getResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Delete_WhenProductMissing_ReturnsNotFound()
    {
        ResetProductStore();

        var response = await _client.DeleteAsync("/Products/does-not-exist");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var message = await ReadMessageAsync(response);
        message.ShouldBe("Product does not exist.");
    }

    [Fact]
    public async Task Delete_WhenProductFound_RemovesProductAndReturnsNoContent()
    {
        var existing = CreateProduct("sku-delete");
        ResetProductStore(existing);

        var response = await _client.DeleteAsync($"/Products/{existing.SKU}");

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        var verification = await _client.GetAsync($"/Products/{existing.SKU}");
        verification.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Update_WhenProductMissing_ReturnsNotFound()
    {
        ResetProductStore();
        var updatedProduct = CreateProduct("sku", title: "Updated");

        var response = await _client.PutAsJsonAsync($"/Products/{updatedProduct.SKU}", updatedProduct);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var message = await ReadMessageAsync(response);
        message.ShouldBe("Product does not exist.");
    }

    [Fact]
    public async Task Update_WhenNotDeactivating_ReturnsUpdatedProductWithoutNotification()
    {
        var existing = CreateProduct("sku-update", isActive: true);
        ResetProductStore(existing);
        var incoming = CreateProduct(
            existing.SKU,
            title: "Updated Title",
            description: "Updated description",
            isActive: true
        );

        var response = await _client.PutAsJsonAsync($"/Products/{existing.SKU}", incoming);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var payload = await DeserializeAsync<Product>(response);
        payload.Title.ShouldBe("Updated Title");
        payload.Description.ShouldBe("Updated description");
        payload.Active.ShouldBeTrue();
        _factory.NotificationSink.SentNotifications.ShouldBeEmpty();
    }

    [Fact]
    public async Task Update_WhenDeactivating_NotifiesBuyerAndReturnsUpdatedProduct()
    {
        var existing = CreateProduct("sku-deactivate", isActive: true);
        ResetProductStore(existing);
        var incoming = CreateProduct(existing.SKU, title: "Inactive", isActive: false);

        var response = await _client.PutAsJsonAsync($"/Products/{existing.SKU}", incoming);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var payload = await DeserializeAsync<Product>(response);
        payload.Active.ShouldBeFalse();
        _factory.NotificationSink.SentNotifications.Single().ShouldBe(
            (existing.BuyerId!, "Product deactivated")
        );
    }

    private static async Task<T> DeserializeAsync<T>(HttpResponseMessage response)
        where T : class
    {
        var payload = await response.Content.ReadFromJsonAsync<T>();
        payload.ShouldNotBeNull();
        return payload!;
    }

    private static async Task<string> ReadMessageAsync(HttpResponseMessage response)
    {
        return (await response.Content.ReadAsStringAsync()).Trim('"');
    }

    private static Product CreateProduct(
        string sku,
        string title = "Sample",
        string? description = "Description",
        string? buyerId = null,
        bool isActive = true
    )
    {
        return new Product
        {
            SKU = sku,
            Title = title,
            Description = description,
            BuyerId = buyerId ?? BuyerStore.Buyers.First().Id,
            Active = isActive,
        };
    }

    private static void ResetProductStore(params Product[] products)
    {
        IEnumerable<Product> source = products is { Length: > 0 } ? products : SeedProducts;
        ProductStore.Products = source.Select(CloneProduct).ToList();
    }

    private static Product CloneProduct(Product product)
    {
        return new Product
        {
            SKU = product.SKU,
            Title = product.Title,
            Description = product.Description,
            BuyerId = product.BuyerId,
            Active = product.Active,
        };
    }
}

public sealed class ProductsApiFactory : WebApplicationFactory<Program>
{
    public TestNotifyService NotificationSink { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<INotify>();
            services.AddSingleton(NotificationSink);
            services.AddSingleton<INotify>(sp => sp.GetRequiredService<TestNotifyService>());
        });
    }

    public void ResetNotifications() => NotificationSink.SentNotifications.Clear();
}

public sealed class TestNotifyService : INotify
{
    public List<(string UserId, string Message)> SentNotifications { get; } = [];

    public void Notify(string userId, string message)
    {
        SentNotifications.Add((userId, message));
    }
}
