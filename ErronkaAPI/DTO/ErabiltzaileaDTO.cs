using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ErronkaAPI.DTO
{
    public class ErabiltzaileaDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("izena")]
        [StringLength(50)]
        public string? Izena { get; set; }

        [JsonPropertyName("pasahitza")]
        public string? Pasahitza { get; set; }

        [JsonPropertyName("rol")]
        [StringLength(50)]
        public string? Rol { get; set; }

        [JsonPropertyName("komandak")]
        public List<KomandaDTO> Komandak { get; set; } = new List<KomandaDTO>();
    }
}
