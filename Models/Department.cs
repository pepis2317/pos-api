using pos_api.Models.Enums;

namespace pos_api.Models
{
    public class Department
    {
        public int Id { get; set; }
        public DepartmentFunction DepartmentFunction { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? Whatsapp { get; set; }
        public Guid AccountId { get; set; }
        public Account? Account { get; set; }
    }
}
