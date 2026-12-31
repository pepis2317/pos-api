namespace pos_api.Models
{
    public abstract class Pricing
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ItemId { get; set; }
        public Item? Item { get; set; }
        public int UnitId { get; set; }
        public Unit? Unit { get; set; }
        public decimal BasePrice { get; set; }
        public int Points { get; set; }
        public decimal Comission { get; set; }
    }
}
