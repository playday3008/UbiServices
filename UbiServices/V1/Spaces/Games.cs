using System.Net.Http;
using System.Text.Json.Nodes;

namespace UbiServices.Public
{
    public partial class V1
    {
        public partial class Spaces
        {
            public static JsonNode? GetGames(string ticket)
            {
                string URL = $"{URL_V1Spaces}/global/ubiconnect/games/api";
                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
                request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={ticket}");

                return Rest.Get(request);
            }
        }
    }
}
