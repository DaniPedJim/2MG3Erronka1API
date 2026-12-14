using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ErronkaAPI.DTO
{
    public class HondakinaDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName ("kantitatea")]
        [Range(1, int.MaxValue)]
        public int Kantitatea { get; set; }
        [JsonPropertyName("arrazoia")]
        [Required]
        [StringLength (200)]
        public string? Arrazoia { get; set; }
        [JsonPropertyName("data")]
        public DateOnly Data { get; set; }
        [JsonPropertyName("osagaia_id")]
        [Range(1, int.MaxValue)]
        public int OsagaiaId { get; set; }
        [JsonPropertyName("osagaia_izena")]
        public string? OsagaiaIzena { get; set; }
    }
}
