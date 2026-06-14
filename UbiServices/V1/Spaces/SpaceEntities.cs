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
            /// Get Space Entities
            /// </summary>
            /// <param name="SpaceId">Space Id</param>
            /// <returns>JObject or Null</returns>
            public static async Task<JsonNode?> GetSpaceEntitiesAsync(string SpaceId)
            {
                if (!Validations.IdValidation(SpaceId))
                    return null;

                string URL = $"{URL_V1Spaces}{SpaceId}/entities";

                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);

                return await Rest.GetAsync(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetSpaceEntitiesAsync"/>.</summary>
            [Obsolete("Use GetSpaceEntitiesAsync instead")]
            public static JsonNode? GetSpaceEntities(string SpaceId)
                => GetSpaceEntitiesAsync(SpaceId).GetAwaiter().GetResult();
            #endregion
        }
    }
}
