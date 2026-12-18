using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ErronkaAPI.DTO
{
    public class KomandaDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("bezero_kop")]
        public int Bezero_kop { get; set; }
        [JsonPropertyName("mahaia_id")]
        public int MahaiaId { get; set; }
        [JsonPropertyName("erabiltzailea_id")]
        public int ErabiltzaileaId { get; set; }
        [JsonPropertyName("egoera")]
        public String? Egoera {  get; set; }

    }
}
