namespace pos_api.Models
{
    public class CustomerGroupDiscountScheme
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ItemId { get; set; }
        public Item? Item { get; set; }
        public int CustomerGroupId { get; set; }
        public CustomerGroup? CustomerGroup { get; set; }
        public int Discount1 { get; set; }
        public int Discount2 { get; set; }
        public int Discount3 { get; set; }
        public int Discount4 { get; set; }
    }
}
