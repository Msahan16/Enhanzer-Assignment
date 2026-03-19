namespace EnhanzerApi.Models;

public class LoginDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class ExternalApiRequest
{
    public string API_Action { get; set; } = "GetLoginData";
    public string Device_Id { get; set; } = "D001";
    public string Sync_Time { get; set; } = "";
    public string Company_Code { get; set; } = "";
    public object API_Body { get; set; } = new { };
}

public class ExternalApiResponse
{
    public List<LocationDetail>? User_Locations { get; set; }
    // Other fields if needed
}
