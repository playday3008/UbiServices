using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace UbiServices.Public
{
    public partial class V1
    {
        public static readonly string URL_Profiles = Urls.GetUrl("v1/profiles");

        public static async Task<JsonNode?> GetConnectionsAsync(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/connections");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        public static async Task<JsonNode?> BlockUserAsync(string token, string sessionId, string ProfileId, string BlockedProfileId, string SpaceId)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}/{ProfileId}/blocks");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                spaceId = SpaceId,
                profileId = BlockedProfileId
            }), Encoding.UTF8, "application/json");
            return await Rest.PostAsync(request);
        }

        public static async Task<JsonNode?> GetAvatarsAsync(string token, string sessionId, string ProfileId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/{ProfileId}/avatars");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        public static async Task<JsonNode?> GetEntitlementsAsync(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/me/global/ubiconnect/entitlement/api/entitlements");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        public static async Task<JsonNode?> GetMetaProgressionAsync(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/me/global/ubiconnect/economy/api/metaprogression");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        public static async Task<JsonNode?> GetUnitsAsync(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/me/global/ubiconnect/economy/api/units");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        public static async Task<JsonNode?> GetTransactionsAsync(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/me/global/ubiconnect/economy/api/units/transactions");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        public static async Task<JsonNode?> GetConsentsAsync(string token, string sessionId, string UserId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/{UserId}/applications/oauth/clients/consents?offset=0&limit=50");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        #region Deprecated Sync Wrappers
        /// <summary>See <see cref="GetConnectionsAsync"/>.</summary>
        [Obsolete("Use GetConnectionsAsync instead")]
        public static JsonNode? GetConnections(string token, string sessionId)
            => GetConnectionsAsync(token, sessionId).GetAwaiter().GetResult();

        /// <summary>See <see cref="BlockUserAsync"/>.</summary>
        [Obsolete("Use BlockUserAsync instead")]
        public static JsonNode? BlockUser(string token, string sessionId, string ProfileId, string BlockedProfileId, string SpaceId)
            => BlockUserAsync(token, sessionId, ProfileId, BlockedProfileId, SpaceId).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetAvatarsAsync"/>.</summary>
        [Obsolete("Use GetAvatarsAsync instead")]
        public static JsonNode? GetAvatars(string token, string sessionId, string ProfileId)
            => GetAvatarsAsync(token, sessionId, ProfileId).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetEntitlementsAsync"/>.</summary>
        [Obsolete("Use GetEntitlementsAsync instead")]
        public static JsonNode? GetEntitlements(string token, string sessionId)
            => GetEntitlementsAsync(token, sessionId).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetMetaProgressionAsync"/>.</summary>
        [Obsolete("Use GetMetaProgressionAsync instead")]
        public static JsonNode? GetMetaProgression(string token, string sessionId)
            => GetMetaProgressionAsync(token, sessionId).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetUnitsAsync"/>.</summary>
        [Obsolete("Use GetUnitsAsync instead")]
        public static JsonNode? GetUnits(string token, string sessionId)
            => GetUnitsAsync(token, sessionId).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetTransactionsAsync"/>.</summary>
        [Obsolete("Use GetTransactionsAsync instead")]
        public static JsonNode? GetTransactions(string token, string sessionId)
            => GetTransactionsAsync(token, sessionId).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetConsentsAsync"/>.</summary>
        [Obsolete("Use GetConsentsAsync instead")]
        public static JsonNode? GetConsents(string token, string sessionId, string UserId)
            => GetConsentsAsync(token, sessionId, UserId).GetAwaiter().GetResult();
        #endregion
    }
}
