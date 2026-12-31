using pos_api.Models.Enums;

namespace pos_api.Models
{
    public class UnitPricing : Pricing
    {
        public int Conversion { get; set; }
        public PricingType PricingType { get; set; }
        public int MarkUpPercent { get; set; }
    }
}
