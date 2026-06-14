using System;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace UbiServices.Public
{
    public partial class V3
    {
        public static readonly string URL_Policies = Urls.GetUrl("v3/policies/");

        public static async Task<JsonNode?> GetPoliciesAsync(string userCountry, string userLocale)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}{userCountry}?languageCode={userLocale}&contentFormat=plain");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);

            return await Rest.GetAsync(request);
        }

        #region Deprecated Sync Wrappers
        /// <summary>See <see cref="GetPoliciesAsync"/>.</summary>
        [Obsolete("Use GetPoliciesAsync instead")]
        public static JsonNode? GetPolicies(string userCountry, string userLocale)
            => GetPoliciesAsync(userCountry, userLocale).GetAwaiter().GetResult();
        #endregion
    }
}
