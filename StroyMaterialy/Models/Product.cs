using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StroyMaterialy.Models
{
    [Table("Products")]
    public class Product
    {
        public Product() { OrderItems = new HashSet<OrderItem>(); }
        [Key, StringLength(20)]
        public string Article { get; set; }
        [Required, StringLength(200)]
        public string Name { get; set; }
        public int CategoryId { get; set; }
        [Required, StringLength(500)]
        public string Description { get; set; }
        public int ManufacturerId { get; set; }
        public int SupplierId { get; set; }
        public decimal Price { get; set; }
        public int UnitId { get; set; }
        public int StockQuantity { get; set; }
        public int DiscountPercent { get; set; }
        [Required, StringLength(500)]
        public string PhotoPath { get; set; }
        public virtual Category Category { get; set; }
        public virtual Manufacturer Manufacturer { get; set; }
        public virtual Supplier Supplier { get; set; }
        public virtual Unit Unit { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}
