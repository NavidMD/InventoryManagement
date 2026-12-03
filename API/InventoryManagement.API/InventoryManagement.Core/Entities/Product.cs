using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Core.Entities
{
    public class Product
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        [StringLength(6)]
        public string SerialNumber { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        [Required]
        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }
        public Inventory? Inventory { get; set; }
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    }
}
