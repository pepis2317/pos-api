using Mediator;

namespace pos_api.Dtos.Users
{
    public class GetUsersRequest : IRequest<GetUsersResponse>
    {
        public string? Query { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
