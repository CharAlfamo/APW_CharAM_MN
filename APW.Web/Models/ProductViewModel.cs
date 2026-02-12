using APW.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace APW.Web.Models
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }

        public string? ProductName { get; set; }

        public int? InventoryId { get; set; }

        public int? SupplierId { get; set; }

        public string? Description { get; set; }

        public decimal? Rating { get; set; }

        public int? CategoryId { get; set; }

        public DateTime? LastModified { get; set; }

        public string? ModifiedBy { get; set; }

        public string? CreatedBy { get; set; }

        public virtual Category? Category { get; set; }

        public virtual Inventory? Inventory { get; set; }

        public virtual Supplier? Supplier { get; set; }
    }
}
