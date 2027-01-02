using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using pos_api.Dtos;
using pos_api.Dtos.Users;
using pos_api.Models;
using pos_api.Services;

namespace pos_api.Handlers.Users
{
    public class EditUserHandler : IRequestHandler<EditUserRequest, GenericResponse>
    {
        private readonly PosDbContext _db;
        private readonly ICacheService _cacheService;

        public EditUserHandler(ICacheService cacheService, PosDbContext db)
        {
            _cacheService = cacheService;
            _db = db;
        }

        public async ValueTask<GenericResponse> Handle(
            EditUserRequest request,
            CancellationToken cancellationToken
        )
        {
            var user = await _db.Users.FirstOrDefaultAsync(
                q => q.Id == request.Id,
                cancellationToken
            );
            if (user == null)
            {
                return new GenericResponse { Success = false, Message = "User does not exist" };
            }

            var existingName = await _db.Users.FirstOrDefaultAsync(
                q => q.Name == request.Name && q.Id != request.Id,
                cancellationToken
            );
            if (existingName != null)
            {
                return new GenericResponse
                {
                    Success = false,
                    Message = "Name already used by another user",
                };
            }
            user.Name = request.Name;
            user.UserGroupId = request.UserGroupId;
            user.DepartmentId = request.DepartmentId;
            user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.Password);
            user.LimitDepartmentAccess = request.LimitDepartmentAccess;
            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);
            await _cacheService.IncrementAsync($"{CacheKeys.APP_CACHE_PREFIX}:users:version");

            return new GenericResponse
            {
                Success = true,
                Message = $"Successfully updated user {user.Name}",
            };
        }
    }
}
