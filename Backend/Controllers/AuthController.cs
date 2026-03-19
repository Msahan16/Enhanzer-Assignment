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
        var externalRequest = new
        {
            API_Action = "GetLoginData",
            Device_Id = "D001",
            Sync_Time = "",
            Company_Code = loginDto.Username,
            API_Body = new
            {
                Username = loginDto.Username,
                Pw = loginDto.Password
            }
        };

        var response = await _httpClient.PostAsJsonAsync("https://ez-staging-api.azurewebsites.net/api/External_Api/POS_Api/Invoke", externalRequest);

        if (!response.IsSuccessStatusCode)
        {
            return Unauthorized("Login failed on external API");
        }

        var content = await response.Content.ReadAsStringAsync();
        // The API returns a JSON that might have User_Locations directly or wrapped.
        // Let's assume it might be complex or direct.
        
        using var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Check for User_Locations in the response.
        if (root.TryGetProperty("User_Locations", out var locationsElement) && locationsElement.ValueKind == JsonValueKind.Array)
        {
            var userLocations = locationsElement.Deserialize<List<LocationDetail>>();

            if (userLocations != null && userLocations.Any())
            {
                // Task: Create a new SQL database (ensure it exists) and table
                await _context.Database.EnsureCreatedAsync();

                // Clear existing locations first? Or just add/update?
                // The prompt says "save the User_Locations list into this table".
                // I'll clear and refill for this sample.
                _context.Location_Details.RemoveRange(_context.Location_Details);
                await _context.Location_Details.AddRangeAsync(userLocations);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, locations = userLocations });
            }
        }

        return Unauthorized("No locations found or login invalid.");
    }

    [HttpGet("locations")]
    public async Task<IActionResult> GetLocations()
    {
        var locations = await _context.Location_Details.ToListAsync();
        return Ok(locations);
    }
}
