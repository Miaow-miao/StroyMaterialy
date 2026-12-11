using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StroyMaterialy.Models
{
    [Table("PickupPoints")]
    public class PickupPoint
    {
        public PickupPoint() { Orders = new HashSet<CustomerOrder>(); }
        [Key]
        public int PickupPointId { get; set; }
        [Required, StringLength(250)]
        public string Address { get; set; }
        public virtual ICollection<CustomerOrder> Orders { get; set; }
    }
}
