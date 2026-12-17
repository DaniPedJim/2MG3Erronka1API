using System.Text.Json.Serialization;


namespace ErronkaAPI.DTO
{
    public class MahaiaDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("kapazitate_max")]
        public int Kapazitate_max { get; set; }
        [JsonPropertyName("egoera")]
        public string? Egoera {  get; set; }

    }
}
