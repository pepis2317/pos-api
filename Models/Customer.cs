using pos_api.Models.Enums;

namespace pos_api.Models
{
    public class Customer
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Contact { get; set; }
        public string? AccountNumber { get; set; }
        public string? AccountNumberName { get; set; }
        public string? Bank { get; set; }
        public string? Province { get; set; }
        public string? PostalCode { get; set; }
        public string? Fax { get; set; }
        public string? Description { get; set; }
        public decimal ARLimitAmount { get; set; }
        public int ARDueDateDays { get; set; }
        public decimal MaxCreditAmount { get; set; }
        public int DueDateDays { get; set; }
        public int CustomerGroupId { get; set; }
        public CustomerGroup? CustomerGroup { get; set; }
        public CustomerDiscountType? CustomerDiscountType { get; set; }
        public int? RegionId { get; set; }
        public Region? Region { get; set; }
        public int? SubRegionId { get; set; }
        public SubRegion? SubRegion { get; set; }
        public Guid? SalesRepId { get; set; }
        public SalesRep? SalesRep { get; set; }

        // Supporting Tax Info
        public TaxDocumentOption TaxDocumentOption { get; set; }
        public string? TaxPayerIdentificationNumber { get; set; }
        public string? NationalIdentityNumber { get; set; }
        public string? BusinessPremisesIdentificationNumber { get; set; }
        public string? Passport { get; set; }
        public string? OtherDocumentId { get; set; }
        public string? TINName { get; set; }
        public string? TaxEmail { get; set; }
        public string? TINAddress { get; set; }
        public string? TaxCountry { get; set; }
        public TaxUsage TaxUsage { get; set; }
        public CustomerTaxValueSource CustomerTaxValueSource { get; set; }
        public TaxType? TaxType { get; set; }
        public int TaxValue { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
