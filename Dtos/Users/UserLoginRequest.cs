using Mediator;

namespace pos_api.Dtos.Users
{
    public class UserLoginRequest : IRequest<UserLoginResponse?>
    {
        public string Name { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
