using System.ComponentModel.DataAnnotations;

namespace APW.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal? Rating { get; set; }
    }
}
