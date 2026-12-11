using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StroyMaterialy.Models
{
    [Table("Units")]
    public class Unit
    {
        public Unit() { Products = new HashSet<Product>(); }
        [Key]
        public int UnitId { get; set; }
        [Required, StringLength(30)]
        public string Name { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
}
