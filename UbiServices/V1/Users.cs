using System;
using System.Net.Http;
using System.Threading.Tasks;
using UbiServices.Records;

namespace UbiServices.Public
{
    public partial class V1
    {
        public static readonly string URL_UsersMe = Urls.GetUrl("v1/users/me");
        /// <summary>
        /// Get User stuff from Ubi
        /// </summary>
        /// <param name="token">Ubi Token</param>
        /// <param name="sessionId">Session Id</param>
        /// <returns>v2UserMe or Null</returns>
        public static async Task<v2UserMe?> GetUsersMeAsync(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, URL_UsersMe);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.PostAsync<v2UserMe>(request);
        }

        #region Deprecated Sync Wrappers
        /// <summary>See <see cref="GetUsersMeAsync"/>.</summary>
        [Obsolete("Use GetUsersMeAsync instead")]
        public static v2UserMe? GetUsersMe(string token, string sessionId)
            => GetUsersMeAsync(token, sessionId).GetAwaiter().GetResult();
        #endregion
    }
}
