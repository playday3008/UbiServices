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
            public static async Task<JsonNode?> GetGamesAsync(string ticket)
            {
                string URL = $"{URL_V1Spaces}/global/ubiconnect/games/api";
                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
                request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={ticket}");

                return await Rest.GetAsync(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetGamesAsync"/>.</summary>
            [Obsolete("Use GetGamesAsync instead")]
            public static JsonNode? GetGames(string ticket)
                => GetGamesAsync(ticket).GetAwaiter().GetResult();
            #endregion
        }
    }
}
