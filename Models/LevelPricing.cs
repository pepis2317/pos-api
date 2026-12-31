using pos_api.Models.Enums;

namespace pos_api.Models
{
    public class LevelPricing : Pricing
    {
        public int Conversion { get; set; }
        public PricingType PricingType { get; set; }
        public int MarkUpPercent2 { get; set; }
        public int MarkUpPercent3 { get; set; }
        public int MarkUpPercent4 { get; set; }
        public int MarkUpPercent5 { get; set; }
        public int MarkUpPercent6 { get; set; }
    }
}
