using System.Text.Json.Nodes;
using RestSharp;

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
            public static JsonNode? GetSpaceParameters(string SpaceId, string ParameterGroup = "")
            {
                if (!Validations.IdValidation(SpaceId))
                    return null;

                string URL = $"{URL_V1Spaces}{SpaceId}/parameters";

                if (ParameterGroup != "")
                {
                    URL += "?parameterGroups=" + ParameterGroup;
                }

                var client = new RestClient(URL);
                var request = new RestRequest();

                request.AddHeader("Ubi-AppId", V3.AppID);

                return Rest.Get(client, request);
            }
        }
    }
}
