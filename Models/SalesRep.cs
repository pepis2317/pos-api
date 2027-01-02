using pos_api.Models.Enums;

namespace pos_api.Models
{
    public class SalesRep
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? City { get; set; }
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
        public CommissionSystem CommissionSystem { get; set; }
        public int CommissionPercentage { get; set; }
        public decimal CommissionAmount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
