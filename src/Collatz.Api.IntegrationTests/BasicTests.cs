using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Text.Json.Serialization;

namespace Collatz.Api.IntegrationTests
{
    // DTO matching snake_case API response
    class ResponseDto<T>
    {
        [JsonPropertyName("is_success")] public bool IsSuccess { get; set; }
        [JsonPropertyName("error_message")] public string? ErrorMessage { get; set; }
        [JsonPropertyName("error_details")] public string? ErrorDetails { get; set; }
        [JsonPropertyName("data")] public T? Data { get; set; }
    }

    public class CollatzControllerIntegrationTests(WebApplicationFactory<Program> factory)
        : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory = factory.WithWebHostBuilder(builder => { });

        [Fact]
        public async Task Get_Collatz_For_Small_Ulong_Value()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/Collatz/6");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var envelope = await response.Content.ReadFromJsonAsync<ResponseDto<List<string>>>();
            Assert.NotNull(envelope);
            Assert.True(envelope!.IsSuccess);
            Assert.NotNull(envelope.Data);
            Assert.Equal(new[] {"6","3","10","5","16","8","4","2","1"}, envelope.Data);
        }
    }
}