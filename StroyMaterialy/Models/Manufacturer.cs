using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StroyMaterialy.Models
{
    [Table("Manufacturers")]
    public class Manufacturer
    {
        public Manufacturer() { Products = new HashSet<Product>(); }
        [Key]
        public int ManufacturerId { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
}
