using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using System.Text.Json;
using EnhanzerApi.Data;
using EnhanzerApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EnhanzerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly HttpClient _httpClient;

    public AuthController(AppDbContext context, HttpClient httpClient)
    {
        _context = context;
        _httpClient = httpClient;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var externalRequest = new Dictionary<string, object>
        {
            ["API_Action"] = "GetLoginData",
            ["Device_Id"] = "D001",
            ["Sync_Time"] = "",
            ["Company_Code"] = loginDto.Username,
            ["API_Body"] = new Dictionary<string, string>
            {
                ["Username"] = loginDto.Username,
                ["Pw"] = loginDto.Password
            }
        };

        var response = await _httpClient.PostAsJsonAsync("https://ez-staging-api.azurewebsites.net/api/External_Api/POS_Api/Invoke", externalRequest);

        if (!response.IsSuccessStatusCode)
        {
            return Unauthorized("Login failed on external API");
        }

        var content = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"[DEBUG] RAW API Response: {content}");

        using var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Check Status_Code - 200 means success
        if (!root.TryGetProperty("Status_Code", out var statusCode) || statusCode.GetInt32() != 200)
        {
            Console.WriteLine($"[DEBUG] Login returned non-200 Status_Code: {statusCode}");
            return Unauthorized(new { success = false, message = "Login failed. Invalid credentials." });
        }

        // Response_Body is an array; User_Locations is inside Response_Body[0]
        if (!root.TryGetProperty("Response_Body", out var responseBody) || responseBody.ValueKind != JsonValueKind.Array)
        {
            return Unauthorized(new { success = false, message = "Unexpected API response format." });
        }

        var firstUser = responseBody.EnumerateArray().FirstOrDefault();
        if (firstUser.ValueKind == JsonValueKind.Undefined)
        {
            return Unauthorized(new { success = false, message = "No user data returned." });
        }

        if (!firstUser.TryGetProperty("User_Locations", out var locationsElement) || locationsElement.ValueKind != JsonValueKind.Array)
        {
            return Unauthorized(new { success = false, message = "No locations found for user." });
        }

        var userLocations = new List<LocationDetail>();
        foreach (var loc in locationsElement.EnumerateArray())
        {
            if (loc.TryGetProperty("Location_Code", out var code) && loc.TryGetProperty("Location_Name", out var name))
            {
                userLocations.Add(new LocationDetail
                {
                    Location_Code = code.GetString() ?? "",
                    Location_Name = name.GetString() ?? ""
                });
            }
        }

        Console.WriteLine($"[DEBUG] Found {userLocations.Count} locations.");

        _context.Location_Details.RemoveRange(_context.Location_Details);
        await _context.Location_Details.AddRangeAsync(userLocations);
        await _context.SaveChangesAsync();

        return Ok(new { success = true, locations = userLocations });
    }

    [HttpGet("locations")]
    public async Task<IActionResult> GetLocations()
    {
        var locations = await _context.Location_Details.ToListAsync();
        return Ok(locations);
    }
}
