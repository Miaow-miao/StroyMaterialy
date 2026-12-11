using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StroyMaterialy.Models
{
    [Table("Suppliers")]
    public class Supplier
    {
        public Supplier() { Products = new HashSet<Product>(); }
        [Key]
        public int SupplierId { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
}
