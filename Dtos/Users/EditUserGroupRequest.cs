using Mediator;

namespace pos_api.Dtos.Users
{
    public class EditUserGroupRequest : IRequest<GenericResponse>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
