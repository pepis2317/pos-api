using Mediator;
using Microsoft.EntityFrameworkCore;
using pos_api.Dtos;
using pos_api.Dtos.Users;
using pos_api.Models;
using pos_api.Services;

namespace pos_api.Handlers.Users
{
    public class EditUserGroupHandler : IRequestHandler<EditUserGroupRequest, GenericResponse>
    {
        private readonly PosDbContext _db;
        private readonly ICacheService _cacheService;

        public EditUserGroupHandler(PosDbContext db, ICacheService cacheService)
        {
            _db = db;
            _cacheService = cacheService;
        }

        public async ValueTask<GenericResponse> Handle(
            EditUserGroupRequest request,
            CancellationToken cancellationToken
        )
        {
            var userGroup = await _db.UserGroups.FirstOrDefaultAsync(
                q => q.Id == request.Id,
                cancellationToken
            );
            if (userGroup == null)
            {
                return new GenericResponse
                {
                    Success = false,
                    Message = "User group does not exist",
                };
            }
            userGroup.Name = request.Name;
            await _db.SaveChangesAsync(cancellationToken);
            await _cacheService.IncrementAsync($"{CacheKeys.APP_CACHE_PREFIX}:user-groups:version");

            return new GenericResponse
            {
                Success = true,
                Message = $"Successfully updated user group {userGroup.Id}",
            };
        }
    }
}
