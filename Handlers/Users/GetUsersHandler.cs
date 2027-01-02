using Mediator;
using Microsoft.EntityFrameworkCore;
using pos_api.Dtos.Users;
using pos_api.Models;
using pos_api.Services;

namespace pos_api.Handlers.Users
{
    public class GetUsersHandler : IRequestHandler<GetUsersRequest, GetUsersResponse>
    {
        private readonly PosDbContext _db;
        private readonly ICacheService _cacheService;

        public GetUsersHandler(PosDbContext db, ICacheService cacheService)
        {
            _db = db;
            _cacheService = cacheService;
        }

        public async ValueTask<GetUsersResponse> Handle(
            GetUsersRequest request,
            CancellationToken cancellationToken
        )
        {
            var version = await _cacheService.GetAsync<long>(
                $"{CacheKeys.APP_CACHE_PREFIX}:users:version"
            );
            var key = $"v{version}:" + CacheKeys.GetUsers(request);
            var cachedResponse = await _cacheService.GetAsync<GetUsersResponse>(key);
            if (cachedResponse != null)
            {
                return cachedResponse;
            }

            var query = _db.Users.AsNoTracking().AsQueryable();
            if (!string.IsNullOrEmpty(request.Query))
            {
                var search = request.Query.Trim().ToLowerInvariant();
                query = query.Where(q => q.Name.ToLower().Contains(search));
            }
            var total = await query.CountAsync(cancellationToken);
            var users = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var response = new GetUsersResponse
            {
                Users = users,
                Total = total,
                Page = request.Page,
            };
            await _cacheService.SetAsync(key, response, TimeSpan.FromMinutes(5));
            return response;
        }
    }
}
