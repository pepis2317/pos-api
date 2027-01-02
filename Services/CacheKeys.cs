using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using pos_api.Dtos.Users;

namespace pos_api.Services
{
    public static class CacheKeys
    {
        public static string APP_CACHE_PREFIX = "pos-api";

        public static string GetUserGroups(GetUserGroupsRequest r)
        {
            var raw = JsonSerializer.Serialize(
                new
                {
                    Query = r.Query?.Trim().ToLowerInvariant(),
                    r.Page,
                    r.PageSize,
                }
            );

            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
            return $"{APP_CACHE_PREFIX}:get-user-groups:{hash}";
        }

        public static string GetUsers(GetUsersRequest r)
        {
            var raw = JsonSerializer.Serialize(
                new
                {
                    Query = r.Query?.Trim().ToLowerInvariant(),
                    r.Page,
                    r.PageSize,
                }
            );

            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
            return $"{APP_CACHE_PREFIX}:get-users:{hash}";
        }
        // public static string GetItems(GetItemsRequest r)
        // {
        //     var raw = JsonSerializer.Serialize(
        //         new
        //         {
        //             Query = r.Query?.Trim().ToLowerInvariant(),
        //             r.Type,
        //             r.Brand,
        //             r.OrderBy,
        //             r.Descending,
        //             r.Page,
        //             r.PageSize,
        //         }
        //     );
        //
        //     var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
        //     return $"get-items:{hash}";
        // }
        //
        // public static string GetCustomers(GetCustomersRequest r)
        // {
        //     var raw = JsonSerializer.Serialize(
        //         new
        //         {
        //             Query = r.Query?.Trim().ToLowerInvariant(),
        //             r.OrderBy,
        //             r.Descending,
        //             r.Page,
        //             r.PageSize,
        //         }
        //     );
        //
        //     var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
        //     return $"get-customers:{hash}";
        // }
        //
        // public static string GetSalesReps(GetSalesRepsRequest r)
        // {
        //     var raw = JsonSerializer.Serialize(
        //         new
        //         {
        //             Query = r.Query?.Trim().ToLowerInvariant(),
        //             r.OrderBy,
        //             r.Descending,
        //             r.Page,
        //             r.PageSize,
        //         }
        //     );
        //     var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
        //     return $"get-sales-reps:{hash}";
        // }
        //
        // public static string GetInvoices(GetInvoicesRequest r)
        // {
        //     var raw = JsonSerializer.Serialize(
        //         new
        //         {
        //             Query = r.Query?.Trim().ToLowerInvariant(),
        //             r.OrderBy,
        //             r.DateFrom,
        //             r.DateTo,
        //             r.SalesRepId,
        //             r.CustomerId,
        //             r.Descending,
        //             r.Page,
        //             r.PageSize,
        //         }
        //     );
        //     var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
        //     return $"get-invoices:{hash}";
        // }
    }
}
