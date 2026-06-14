using System;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace UbiServices.Public
{
    public partial class V2
    {
        public static readonly string URL_ProfilesMe = Urls.GetUrl("v2/profiles/me");

        public static async Task<JsonNode?> GetIPAsync(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_ProfilesMe}/iplocation");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        public static async Task<JsonNode?> GetFromIPAsync(string token, string sessionId, string IP)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, Urls.GetUrl("v2/iplocation/") + IP);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        #region Deprecated Sync Wrappers
        /// <summary>See <see cref="GetIPAsync"/>.</summary>
        [Obsolete("Use GetIPAsync instead")]
        public static JsonNode? GetIP(string token, string sessionId)
            => GetIPAsync(token, sessionId).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetFromIPAsync"/>.</summary>
        [Obsolete("Use GetFromIPAsync instead")]
        public static JsonNode? GetFromIP(string token, string sessionId, string IP)
            => GetFromIPAsync(token, sessionId, IP).GetAwaiter().GetResult();
        #endregion
    }
}
