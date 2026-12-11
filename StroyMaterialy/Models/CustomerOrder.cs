using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StroyMaterialy.Models
{
    [Table("Orders")]
    public class CustomerOrder
    {
        public CustomerOrder() { Items = new HashSet<OrderItem>(); }
        [Key]
        public int OrderId { get; set; }
        public int ClientId { get; set; }
        public int PickupPointId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int ReceiveCode { get; set; }
        [Required, StringLength(30)]
        public string Status { get; set; }
        public virtual User Client { get; set; }
        public virtual PickupPoint PickupPoint { get; set; }
        public virtual ICollection<OrderItem> Items { get; set; }
    }
}
