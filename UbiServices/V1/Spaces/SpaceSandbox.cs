using System;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace UbiServices.Public
{
    public partial class V1
    {
        public partial class Spaces
        {
            /// <summary>
            /// Get Space Sandboxes
            /// </summary>
            /// <param name="SpaceId">Space Id</param>
            /// <returns>JObject or Null</returns>
            public static async Task<JsonNode?> GetSpaceSandboxAsync(string SpaceId)
            {
                if (!Validations.IdValidation(SpaceId))
                    return null;

                string URL = $"{URL_V1Spaces}{SpaceId}/sandboxes";

                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);

                return await Rest.GetAsync(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetSpaceSandboxAsync"/>.</summary>
            [Obsolete("Use GetSpaceSandboxAsync instead")]
            public static JsonNode? GetSpaceSandbox(string SpaceId)
                => GetSpaceSandboxAsync(SpaceId).GetAwaiter().GetResult();
            #endregion
        }
    }
}
