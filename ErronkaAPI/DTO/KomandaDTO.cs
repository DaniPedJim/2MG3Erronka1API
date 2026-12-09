using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ErronkaAPI.DTO
{
    public class KomandaDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

    }
}
