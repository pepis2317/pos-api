using pos_api.Models.Enums;

namespace pos_api.Models
{
    public class Supplier
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Contact { get; set; }
        public string? Province { get; set; }
        public string? PostalCode { get; set; }
        public string? Fax { get; set; }
        public string? AccountNumber { get; set; }
        public string? AccountNumberName { get; set; }
        public string? Bank { get; set; }
        public string? TaxPayerIdNumber { get; set; }
        public string? Description { get; set; }
        public int DueDateDays { get; set; }
        public TaxUsage TaxUsage { get; set; }
        public SupplierTaxValueSource SupplierTaxValueSource { get; set; }
        public TaxType? TaxType { get; set; }
        public int TaxValue { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
