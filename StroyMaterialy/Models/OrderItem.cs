using System.ComponentModel.DataAnnotations.Schema;

namespace StroyMaterialy.Models
{
    [Table("OrderItems")]
    public class OrderItem
    {
        public int OrderId { get; set; }
        public string Article { get; set; }
        public int Quantity { get; set; }
        public virtual CustomerOrder Order { get; set; }
        public virtual Product Product { get; set; }
    }
}
