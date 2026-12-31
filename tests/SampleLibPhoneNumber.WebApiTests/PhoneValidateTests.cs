using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

using SampleLibPhoneNumber.WebApi;

namespace SampleLibPhoneNumber.WebApiTests;

public sealed class PhoneValidateTests(WebApplicationFactory<PhoneValidateResponse> factory)
    : IClassFixture<WebApplicationFactory<PhoneValidateResponse>>
{
    [Theory]
    [InlineData("phone=0912345678", "+886912345678", "+886 912 345 678", "0912 345 678", "tel:+886-912-345-678")]
    [InlineData("phone=%2B886%20912%20345%20678&defaultRegion=US", "+886912345678", "+886 912 345 678", "0912 345 678", "tel:+886-912-345-678")]
    [InlineData("phone=2015550123&defaultRegion=US", "+12015550123", "+1 201-555-0123", "(201) 555-0123", "tel:+1-201-555-0123")]
    public async Task Parsable_Number_Is_Returned_In_Every_Format(string query, string e164, string international, string national, string rfc3966)
    {
        using var client = factory.CreateClient();

        var result = await client.GetFromJsonAsync<PhoneValidateResponse>($"/phone/Validate?{query}");

        Assert.NotNull(result);
        Assert.Equal(e164, result.E164);
        Assert.Equal(international, result.International);
        Assert.Equal(national, result.National);
        Assert.Equal(rfc3966, result.RFC3966);
    }

    [Theory]
    [InlineData("phone=abc")]
    [InlineData("phone=")]
    [InlineData("phone=%20")]
    [InlineData("phone=0912345678&defaultRegion=ZZ")]
    public async Task Empty_Or_Unparsable_Number_Returns_Bad_Request_With_Message(string query)
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync($"/phone/Validate?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.False(string.IsNullOrWhiteSpace(error?.Message));
    }

    [Theory]
    [InlineData("Development", HttpStatusCode.OK)]
    [InlineData("Production", HttpStatusCode.NotFound)]
    public async Task OpenApi_Document_Is_Only_Published_In_Development(string environment, HttpStatusCode expected)
    {
        using var app = factory.WithWebHostBuilder(builder => builder.UseEnvironment(environment));
        using var client = app.CreateClient();

        using var response = await client.GetAsync("/openapi/v1.json");

        Assert.Equal(expected, response.StatusCode);
    }
}
