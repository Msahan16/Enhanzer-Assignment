using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EnhanzerApi.Models;

[Table("Location_Details")]
public class LocationDetail
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [Column("location_code")]
    [JsonPropertyName("location_code")]
    public string Location_Code { get; set; } = string.Empty;

    [Column("location_name")]
    [JsonPropertyName("location_name")]
    public string Location_Name { get; set; } = string.Empty;
}
