using Mediator;

namespace pos_api.Dtos.Users
{
    public class EditUserRequest : IRequest<GenericResponse>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int UserGroupId { get; set; }
        public bool LimitDepartmentAccess { get; set; }
        public int? DepartmentId { get; set; }
    }
}
