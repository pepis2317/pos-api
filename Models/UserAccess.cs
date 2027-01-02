using pos_api.Models.Enums;

namespace pos_api.Models
{
    public class UserAccess
    {
        public int UserGroupId { get; set; }
        public AccessModule AccessModule { get; set; }
        public bool CanCreate { get; set; }
        public bool CanRead { get; set; }
        public bool CanUpdate { get; set; }
        public bool CanDelete { get; set; }
    }
}
