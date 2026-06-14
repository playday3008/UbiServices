using System;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace UbiServices.Others
{
    public class GameStatus
    {
        public static async Task<JsonNode?> GetGameStatusAsync(string AppId)
        {
            string URL = $"https://game-status-api.ubisoft.com/v1/instances?appIds={AppId}";
            var request = new HttpRequestMessage(HttpMethod.Get, URL);

            return await Rest.GetAsync(request);
        }

        #region Deprecated Sync Wrappers
        /// <summary>See <see cref="GetGameStatusAsync"/>.</summary>
        [Obsolete("Use GetGameStatusAsync instead")]
        public static JsonNode? GetGameStatus(string AppId)
            => GetGameStatusAsync(AppId).GetAwaiter().GetResult();
        #endregion
    }
}
