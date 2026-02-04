using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace APW.Web.Models
{
    public class ProductViewModel
    {
        [JsonPropertyName("productId")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [JsonPropertyName("productName")]
        public string? ProductName { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero")]
        [JsonPropertyName("rating")]
        public decimal? Rating { get; set; }

    }
}
