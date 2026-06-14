using System;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace UbiServices.Public
{
    public partial class V2
    {
        public partial class Applications
        {
            /// <summary>
            /// Get Application Configuration
            /// </summary>
            /// <param name="ApplicationId">Ubi-AppId</param>
            /// <returns>JObject or Null</returns>
            public static async Task<JsonNode?> GetApplicationConfigAsync(string ApplicationId)
            {
                if (!Validations.IdValidation(ApplicationId))
                    return null;

                string URL = $"{URL_V2Applications}{ApplicationId}/configuration";
                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", ApplicationId);

                return await Rest.GetAsync(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetApplicationConfigAsync"/>.</summary>
            [Obsolete("Use GetApplicationConfigAsync instead")]
            public static JsonNode? GetApplicationConfig(string ApplicationId)
                => GetApplicationConfigAsync(ApplicationId).GetAwaiter().GetResult();
            #endregion
        }
    }
}
