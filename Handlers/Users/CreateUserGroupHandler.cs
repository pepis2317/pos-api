using Mediator;
using Microsoft.EntityFrameworkCore;
using pos_api.Dtos;
using pos_api.Dtos.Users;
using pos_api.Models;
using pos_api.Services;

namespace pos_api.Handlers.Users
{
    public class CreateUserGroupHandler : IRequestHandler<CreateUserGroupRequest, GenericResponse>
    {
        private readonly PosDbContext _db;
        private readonly ICacheService _cacheService;

        public CreateUserGroupHandler(PosDbContext db, ICacheService cacheService)
        {
            _db = db;
            _cacheService = cacheService;
        }

        public async ValueTask<GenericResponse> Handle(
            CreateUserGroupRequest request,
            CancellationToken cancellationToken
        )
        {
            var existing = await _db.UserGroups.FirstOrDefaultAsync(
                q => q.Name == request.Name.ToUpper(),
                cancellationToken
            );
            if (existing != null)
            {
                return new GenericResponse { Success = false, Message = "User group exists" };
            }
            var toInsert = new UserGroup { Name = request.Name.ToUpper() };
            _db.UserGroups.Add(toInsert);
            await _db.SaveChangesAsync(cancellationToken);
            await _cacheService.IncrementAsync($"{CacheKeys.APP_CACHE_PREFIX}:user-groups:version");

            return new GenericResponse { Success = true, Message = "Success" };
        }
    }
}
