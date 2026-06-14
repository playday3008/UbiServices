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
            /// Get Space Battlepasses
            /// </summary>
            /// <param name="SpaceId">Space Id</param>
            /// <returns>JObject or Null</returns>
            public static async Task<JsonNode?> GetSpaceBattlepassesAsync(string SpaceId, string AuthTicket)
            {
                if (!Validations.IdValidation(SpaceId))
                    return null;

                string URL = $"{URL_V1Spaces}{SpaceId}/battlepasses";

                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
                request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={AuthTicket}");

                return await Rest.GetAsync(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetSpaceBattlepassesAsync"/>.</summary>
            [Obsolete("Use GetSpaceBattlepassesAsync instead")]
            public static JsonNode? GetSpaceBattlepasses(string SpaceId, string AuthTicket)
                => GetSpaceBattlepassesAsync(SpaceId, AuthTicket).GetAwaiter().GetResult();
            #endregion
        }
    }
}
