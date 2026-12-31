namespace pos_api.Models
{
    // TODO: maybe change this to abstract once you have concrete classes?
    public class JournalEntry
    {
        public string Id { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateOnly Date { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<JournalLine> JournalLines { get; set; } = [];
    }
}
