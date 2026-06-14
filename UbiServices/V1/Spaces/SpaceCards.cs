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
            /// Get Space Cards
            /// </summary>
            /// <param name="SpaceId">Space Id</param>
            /// <returns>JObject or Null</returns>
            public static async Task<JsonNode?> GetSpaceCardsAsync(string SpaceId)
            {
                if (!Validations.IdValidation(SpaceId))
                    return null;

                string URL = $"{URL_V1Spaces}{SpaceId}/cards";

                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);

                return await Rest.GetAsync(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetSpaceCardsAsync"/>.</summary>
            [Obsolete("Use GetSpaceCardsAsync instead")]
            public static JsonNode? GetSpaceCards(string SpaceId)
                => GetSpaceCardsAsync(SpaceId).GetAwaiter().GetResult();
            #endregion
        }
    }
}
