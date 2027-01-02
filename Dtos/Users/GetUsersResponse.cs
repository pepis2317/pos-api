using pos_api.Models;

namespace pos_api.Dtos.Users
{
    public class GetUsersResponse
    {
        public List<User> Users { get; set; } = [];
        public int Total { get; set; }
        public int Page { get; set; }
    }
}
