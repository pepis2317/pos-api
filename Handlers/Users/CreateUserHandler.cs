using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using pos_api.Dtos;
using pos_api.Dtos.Users;
using pos_api.Models;
using pos_api.Services;

namespace pos_api.Handlers.Users
{
    public class CreateUserHandler : IRequestHandler<CreateUserRequest, GenericResponse>
    {
        private readonly PosDbContext _db;
        private readonly ICacheService _cacheService;

        public CreateUserHandler(PosDbContext db, ICacheService cacheService)
        {
            _db = db;
            _cacheService = cacheService;
        }

        public async ValueTask<GenericResponse> Handle(
            CreateUserRequest request,
            CancellationToken cancellationToken
        )
        {
            var user = await _db.Users.FirstOrDefaultAsync(
                q => q.Name == request.Name,
                cancellationToken
            );
            if (user != null)
            {
                return new GenericResponse { Success = false, Message = "User exists" };
            }

            var group = await _db.UserGroups.FirstOrDefaultAsync(
                q => q.Id == request.UserGroupId,
                cancellationToken
            );
            if (group == null)
            {
                return new GenericResponse { Success = false, Message = "Group does not exist" };
            }

            var department = await _db.Departments.FirstOrDefaultAsync(
                q => q.Id == request.DepartmentId,
                cancellationToken
            );

            if (department == null)
            {
                return new GenericResponse
                {
                    Success = false,
                    Message = "Department does not exist",
                };
            }

            var toInsert = new User
            {
                Name = request.Name,
                UserGroupId = request.UserGroupId,
                LimitDepartmentAccess = request.LimitDepartmentAccess,
                DepartmentId = request.DepartmentId,
            };

            toInsert.PasswordHash = new PasswordHasher<User>().HashPassword(
                toInsert,
                request.Password
            );

            _db.Users.Add(toInsert);
            await _db.SaveChangesAsync(cancellationToken);
            await _cacheService.IncrementAsync($"{CacheKeys.APP_CACHE_PREFIX}:users:version");

            return new GenericResponse
            {
                Success = true,
                Message = $"Successfully added user {request.Name}",
            };
        }
    }
}
