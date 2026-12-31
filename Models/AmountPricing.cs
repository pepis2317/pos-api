using pos_api.Models.Enums;

namespace pos_api.Models
{
    public class AmountPricing : Pricing
    {
        public int Conversion { get; set; }
        public PricingType PricingType { get; set; }
        public decimal Amount1 { get; set; }
        public int MarkUpPercent1 { get; set; }
        public decimal Amount2 { get; set; }
        public int MarkUpPercent2 { get; set; }
        public decimal Amount3 { get; set; }
        public int MarkUpPercent3 { get; set; }
        public decimal Amount4 { get; set; }
        public int MarkUpPercent4 { get; set; }
    }
}
