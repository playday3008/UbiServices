using System;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using UbiServices.Records;

namespace UbiServices.Public
{
    public partial class V2
    {
        public static readonly string URL_UsersMe = Urls.GetUrl("v2/users/me");
        public static readonly string URL_User = Urls.GetUrl("v2/users");
        /// <summary>
        /// Get User stuff from Ubi
        /// </summary>
        /// <param name="token">Ubi Token</param>
        /// <param name="sessionId">Session Id</param>
        /// <returns>v2UserMe or Null</returns>
        public static async Task<v2UserMe?> GetUsersMeAsync(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, URL_UsersMe);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync<v2UserMe>(request);
        }


        public static async Task<JsonNode?> GetCommunicationPreferencesAsync(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_UsersMe}/communicationPreferences");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        public static async Task<JsonNode?> ConnectSteamAsync(string steamtoken, string uplaytoken, string sessionId, string userId)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_UsersMe}/{userId}/profiles");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"steam t={steamtoken}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);
            request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");
            request.Headers.TryAddWithoutValidation("User-Agent", "Massgate");

            request.Content = new StringContent("{\"otherTicket\":\"" + uplaytoken + "\"}", Encoding.UTF8, "application/json");
            return await Rest.PostAsync(request);
        }

        #region Deprecated Sync Wrappers
        /// <summary>See <see cref="GetUsersMeAsync"/>.</summary>
        [Obsolete("Use GetUsersMeAsync instead")]
        public static v2UserMe? GetUsersMe(string token, string sessionId)
            => GetUsersMeAsync(token, sessionId).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetCommunicationPreferencesAsync"/>.</summary>
        [Obsolete("Use GetCommunicationPreferencesAsync instead")]
        public static JsonNode? GetCommunicationPreferences(string token, string sessionId)
            => GetCommunicationPreferencesAsync(token, sessionId).GetAwaiter().GetResult();

        /// <summary>See <see cref="ConnectSteamAsync"/>.</summary>
        [Obsolete("Use ConnectSteamAsync instead")]
        public static JsonNode? ConnectSteam(string steamtoken, string uplaytoken, string sessionId, string userId)
            => ConnectSteamAsync(steamtoken, uplaytoken, sessionId, userId).GetAwaiter().GetResult();
        #endregion
    }
}
