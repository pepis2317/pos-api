using Mediator;
using Microsoft.EntityFrameworkCore;
using pos_api.Dtos.Users;
using pos_api.Models;
using pos_api.Services;

namespace pos_api.Handlers.Users
{
    public class GetUserGroupsHandler : IRequestHandler<GetUserGroupsRequest, GetUserGroupsResponse>
    {
        private readonly PosDbContext _db;
        private readonly ICacheService _cacheService;

        public GetUserGroupsHandler(PosDbContext db, ICacheService cacheService)
        {
            _db = db;
            _cacheService = cacheService;
        }

        public async ValueTask<GetUserGroupsResponse> Handle(
            GetUserGroupsRequest request,
            CancellationToken cancellationToken
        )
        {
            var version = await _cacheService.GetAsync<long>(
                $"{CacheKeys.APP_CACHE_PREFIX}:user-groups:version"
            );
            var key = $"v{version}:" + CacheKeys.GetUserGroups(request);
            var cachedResponse = await _cacheService.GetAsync<GetUserGroupsResponse>(key);
            if (cachedResponse != null)
            {
                return cachedResponse;
            }

            var query = _db.UserGroups.AsNoTracking().AsQueryable();
            if (!string.IsNullOrEmpty(request.Query))
            {
                var search = request.Query.Trim().ToLowerInvariant();
                query = query.Where(q =>
                    q.Id.ToString().ToLower().Contains(search) || q.Name.ToLower().Contains(search)
                );
            }
            var total = await query.CountAsync(cancellationToken);
            var userGroups = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var response = new GetUserGroupsResponse
            {
                UserGroups = userGroups,
                Total = total,
                Page = request.Page,
            };
            await _cacheService.SetAsync(key, response, TimeSpan.FromMinutes(5));
            return response;
        }
    }
}
