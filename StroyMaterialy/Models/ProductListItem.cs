namespace StroyMaterialy.Models
{
    public class ProductListItem
    {
        public string Article { get; set; }
        public string Name { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string ManufacturerName { get; set; }
        public string SupplierName { get; set; }
        public string UnitName { get; set; }
        public decimal Price { get; set; }
        public decimal FinalPrice { get; set; }
        public int StockQuantity { get; set; }
        public int DiscountPercent { get; set; }
        public string PhotoPath { get; set; }
        public bool HasDiscount { get { return DiscountPercent > 0; } }
    }
}
