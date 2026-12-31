namespace pos_api.Models
{
    public class JournalLine
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string JournalEntryId { get; set; } = string.Empty;
        public JournalEntry? JournalEntry { get; set; }
        public Guid AccountId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
