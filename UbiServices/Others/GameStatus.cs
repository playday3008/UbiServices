using System.Net.Http;
using System.Text.Json.Nodes;

namespace UbiServices.Others
{
    public class GameStatus
    {
        public static JsonNode? GetGameStatus(string AppId)
        {
            string URL = $"https://game-status-api.ubisoft.com/v1/instances?appIds={AppId}";
            var request = new HttpRequestMessage(HttpMethod.Get, URL);

            return Rest.Get(request);
        }
    }
}
