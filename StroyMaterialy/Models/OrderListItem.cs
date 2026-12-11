using System;

namespace StroyMaterialy.Models
{
    public class OrderListItem
    {
        public int OrderId { get; set; }
        public string ArticlesSummary { get; set; }
        public string ClientName { get; set; }
        public string PickupAddress { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int ReceiveCode { get; set; }
        public string Status { get; set; }
    }
}
