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
            /// Get Space Parameters
            /// </summary>
            /// <param name="SpaceId">Space Id</param>
            /// <param name="ParameterGroup">Filter by ParameterGroup</param>
            /// <returns>JObject or Null</returns>
            public static async Task<JsonNode?> GetSpaceParametersAsync(string SpaceId, string ParameterGroup = "")
            {
                if (!Validations.IdValidation(SpaceId))
                    return null;

                string URL = $"{URL_V1Spaces}{SpaceId}/parameters";

                if (ParameterGroup != "")
                {
                    URL += "?parameterGroups=" + ParameterGroup;
                }

                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);

                return await Rest.GetAsync(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetSpaceParametersAsync"/>.</summary>
            [Obsolete("Use GetSpaceParametersAsync instead")]
            public static JsonNode? GetSpaceParameters(string SpaceId, string ParameterGroup = "")
                => GetSpaceParametersAsync(SpaceId, ParameterGroup).GetAwaiter().GetResult();
            #endregion
        }
    }
}
