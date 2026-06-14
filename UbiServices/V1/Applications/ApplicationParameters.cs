using System;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace UbiServices.Public
{
    public partial class V1
    {
        public partial class Applications
        {
            /// <summary>
            /// Get Application Parameters
            /// </summary>
            /// <param name="ApplicationId">Ubi-AppId</param>
            /// <returns>JObject or Null</returns>
            public static async Task<JsonNode?> GetApplicationParametersAsync(string ApplicationId)
            {
                if (!Validations.IdValidation(ApplicationId))
                    return null;

                string URL = $"{URL_V1Applications}{ApplicationId}/parameters";
                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", ApplicationId);

                return await Rest.GetAsync(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetApplicationParametersAsync"/>.</summary>
            [Obsolete("Use GetApplicationParametersAsync instead")]
            public static JsonNode? GetApplicationParameters(string ApplicationId)
                => GetApplicationParametersAsync(ApplicationId).GetAwaiter().GetResult();
            #endregion
        }
    }
}
