using System.Net.Http;
using System.Text.Json.Nodes;

namespace UbiServices.Public
{
    public partial class V1
    {
        public partial class Spaces
        {
            /// <summary>
            /// Get Space Challenges
            /// </summary>
            /// <param name="SpaceId">Space Id</param>
            /// <returns>JObject or Null</returns>
            public static JsonNode? GetSpaceChallenges(string SpaceId)
            {
                if (!Validations.IdValidation(SpaceId))
                    return null;

                string URL = $"{URL_V1Spaces}{SpaceId}/challenges";

                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);

                return Rest.Get(request);
            }
        }
    }
}
