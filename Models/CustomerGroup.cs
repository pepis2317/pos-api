namespace pos_api.Models
{
    public class CustomerGroup
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Discount { get; set; }
        public int PriceLevel { get; set; }
    }
}
