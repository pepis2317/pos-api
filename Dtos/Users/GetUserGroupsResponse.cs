using pos_api.Models;

namespace pos_api.Dtos.Users
{
    public class GetUserGroupsResponse
    {
        public List<UserGroup> UserGroups { get; set; } = [];
        public int Total { get; set; }
        public int Page { get; set; }
    }
}
