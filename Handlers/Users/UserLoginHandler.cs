using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using pos_api.Dtos.Users;
using pos_api.Models;

namespace pos_api.Handlers.Users
{
    public class UserLoginHandler : IRequestHandler<UserLoginRequest, UserLoginResponse?>
    {
        private readonly PosDbContext _db;

        public UserLoginHandler(PosDbContext db)
        {
            _db = db;
        }

        public async ValueTask<UserLoginResponse?> Handle(
            UserLoginRequest request,
            CancellationToken cancellationToken
        )
        {
            var user = await _db.Users.FirstOrDefaultAsync(
                q => q.Name == request.Name,
                cancellationToken
            );

            if (user == null)
                return null;

            var check = new PasswordHasher<User>().VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password
            );

            if (check == PasswordVerificationResult.Failed)
                return null;

            return new UserLoginResponse { Name = user.Name, Id = user.Id.ToString() };
        }
    }
}
