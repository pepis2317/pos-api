using pos_api.Models.Enums;

namespace pos_api.Models
{
    public class Item
    {
        // General Info
        public Guid Id { get; set; } = Guid.NewGuid();
        public ItemClass ItemClass { get; set; }
        public bool IsSerial { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int ItemTypeId { get; set; }
        public ItemType? ItemType { get; set; }
        public int BrandId { get; set; }
        public Brand? Brand { get; set; }
        public string? Rack { get; set; }
        public ItemStatus ItemStatus { get; set; }
        public int MinStock { get; set; }
        public Guid SupplierId { get; set; }
        public Supplier? Supplier { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Pricing Scheme
        public List<Pricing> Pricings { get; set; } = [];

        // Customer Group Discount Scheme
        public List<CustomerGroupDiscountScheme> CustomerGroupDiscountSchemes { get; set; } = [];

        // Supporting Tax Info
        public TaxType TaxType { get; set; }
        public int? TaxValue { get; set; }
        public string? RefCode { get; set; }
        public GoodsOrServices GoodsOrServices { get; set; }

        // Accounting
        public Guid CostOfGoodsSoldAccountId { get; set; }
        public Account? CostOfGoodsSoldAccount { get; set; }
        public Guid SalesRevenueAccountId { get; set; }
        public Account? SalesRevenueAccount { get; set; }
        public Guid ServicesRevenueAccountId { get; set; }
        public Account? ServicesRevenueAccount { get; set; }
        public Guid SupplyAccountId { get; set; }
        public Account? SupplyAccount { get; set; }
        public Guid NonInventoryCostAccountId { get; set; }
        public Account? NonInventoryCostAccount { get; set; }
        public Guid OtherSupplyAccountId { get; set; }
        public Account? OtherSupplyAccount { get; set; }
        public Guid LaborCostAccountId { get; set; }
        public Account? LaborCostAccount { get; set; }
        public Guid OverheadCostAccountId { get; set; }
        public Account? OverheadCostAccount { get; set; }
    }
}
