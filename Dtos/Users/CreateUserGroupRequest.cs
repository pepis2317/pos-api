using Mediator;

namespace pos_api.Dtos.Users
{
    public class CreateUserGroupRequest : IRequest<GenericResponse>
    {
        public string Name { get; set; } = string.Empty;
    }
}
