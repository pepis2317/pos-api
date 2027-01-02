using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using StackExchange.Redis;

namespace pos_api.Services
{
    public class RedisTicketStore : ITicketStore
    {
        private readonly IDatabase _db;

        public RedisTicketStore(IConnectionMultiplexer redis)
        {
            _db = redis.GetDatabase();
        }

        public Task RemoveAsync(string key) => _db.KeyDeleteAsync(key);

        public async Task RenewAsync(string key, AuthenticationTicket ticket)
        {
            var ttl = ticket.Properties.ExpiresUtc!.Value - DateTimeOffset.UtcNow;
            if (ttl <= TimeSpan.Zero)
                return;
            await _db.StringSetAsync(key, TicketSerializer.Default.Serialize(ticket), ttl);
        }

        public async Task<AuthenticationTicket?> RetrieveAsync(string key)
        {
            byte[]? bytes = await _db.StringGetAsync(key);
            return bytes is null ? null : TicketSerializer.Default.Deserialize(bytes);
        }

        public async Task<string> StoreAsync(AuthenticationTicket ticket)
        {
            var key = "pos-api:session:" + Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            await RenewAsync(key, ticket);
            return key;
        }
    }
}
