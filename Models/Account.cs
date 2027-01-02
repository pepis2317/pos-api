using pos_api.Models.Enums;

namespace pos_api.Models
{
    public class Account
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public AccountType AccountType { get; set; }
        public AccountPosition AccountPosition { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsCashOrBank { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
