using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace ErronkaAPI.DTO
{
    public class IngredienteaDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }


        [JsonPropertyName("izena")]
        [Required]
        [StringLength(100)]
        public string? Izena { get; set; }

        [JsonPropertyName("stock_kop")]
        [Range(0, int.MaxValue)]
        public int Stock_kop {  get; set; }

        [JsonPropertyName("neurri_unitatea")]
        [Required]
        [StringLength(20)]
        public string? Neurri_unitatea { get; set;}


        [JsonPropertyName("stock_min")]
        [Range(0, int.MaxValue)]
        public int Stock_min {  get; set; }

        }
}
