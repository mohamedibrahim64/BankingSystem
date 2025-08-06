using BankingSystem.API;
using BankingSystem.Application.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

public class AuthIntegrationTests : IClassFixture<TestWebAppFactory>
{
    private readonly HttpClient _client;

    public AuthIntegrationTests(TestWebAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_ReturnsSuccess()
    {
        var payload = new
        {
            UserName = "mohamed1",
            Email = "mohamed@email.com",
            Password = "Test123!"
        };

        var response = await _client.PostAsJsonAsync("/api/auth/register", payload);
        var json = await response.Content.ReadAsStringAsync();

        Console.WriteLine("STATUS: " + response.StatusCode);
        Console.WriteLine("BODY: " + json);

        response.EnsureSuccessStatusCode(); // this will throw on 400
    }


    [Fact]
    public async Task Login_ReturnsJwtToken()
    {
        //// Step 1: Register a user first (setup)
        //var registerPayload = new
        //{
        //    UserName = "login_test_user",
        //    Email = "login@test.com",
        //    Password = "Test123!"
        //};

        //var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", registerPayload);
        //registerResponse.EnsureSuccessStatusCode();

        // Step 2: Try to login with the same credentials
        var loginPayload = new
        {
            UserName = "mo",
            Password = "123456"
        };

        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginPayload);
        var json = await loginResponse.Content.ReadAsStringAsync();

        Console.WriteLine("LOGIN STATUS: " + loginResponse.StatusCode);
        Console.WriteLine("LOGIN BODY: " + json);

        loginResponse.EnsureSuccessStatusCode();

        // Step 3: Parse the response and check token
        var result = System.Text.Json.JsonDocument.Parse(json);
        var token = result.RootElement.GetProperty("token").GetString();

        Assert.False(string.IsNullOrWhiteSpace(token)); // JWT must exist
    }



}

