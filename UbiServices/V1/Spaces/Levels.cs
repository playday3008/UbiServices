using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace UbiServices.Public
{
    public partial class V1
    {
        public partial class Spaces
        {
            public static async Task<JsonNode?> GetLevelAsync(string ticket, string level)
            {
                string URL = $"{URL_V1Spaces}/global/ubiconnect/economy/api/metaprogression?levels={level}";
                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
                request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={ticket}");

                return await Rest.GetAsync(request);
            }

            public static async Task<JsonNode?> GetLevelsAsync(string ticket, List<string> levels)
            {
                string jointed = "";
                if (levels.Count == 1)
                {
                    jointed = levels[0];
                }
                else if (levels.Count >= 10)
                {
                    Console.WriteLine("You cannot get more than 10 lvl once");
                    return null;
                }
                else
                {
                    jointed = string.Join(",", levels);
                }

                string URL = $"{URL_V1Spaces}/global/ubiconnect/economy/api/metaprogression?levels={jointed}";
                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
                request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={ticket}");

                return await Rest.GetAsync(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetLevelAsync"/>.</summary>
            [Obsolete("Use GetLevelAsync instead")]
            public static JsonNode? GetLevel(string ticket, string level)
                => GetLevelAsync(ticket, level).GetAwaiter().GetResult();

            /// <summary>See <see cref="GetLevelsAsync"/>.</summary>
            [Obsolete("Use GetLevelsAsync instead")]
            public static JsonNode? GetLevels(string ticket, List<string> levels)
                => GetLevelsAsync(ticket, levels).GetAwaiter().GetResult();
            #endregion
        }
    }
}
