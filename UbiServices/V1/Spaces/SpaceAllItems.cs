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
            /// Get All Items from Space
            /// </summary>
            /// <param name="SpaceId">Space Id</param>
            /// <param name="AuthTicket"></param>
            /// <param name="LocaleCode"></param>
            /// <returns>JObject or Null</returns>
            public static async Task<JsonNode?> GetSpaceAllItemsAsync(string SpaceId, string AuthTicket, Enums.LocaleCode LocaleCode = Enums.LocaleCode.en_US)
            {
                if (!Validations.IdValidation(SpaceId))
                    return null;

                string URL = $"{URL_V1Spaces}{SpaceId}/items/all";

                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
                request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={AuthTicket}");
                request.Headers.TryAddWithoutValidation("Ubi-LocaleCode", LocaleCode.ToString().Replace("_", "-"));

                return await Rest.GetAsync(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetSpaceAllItemsAsync"/>.</summary>
            [Obsolete("Use GetSpaceAllItemsAsync instead")]
            public static JsonNode? GetSpaceAllItems(string SpaceId, string AuthTicket, Enums.LocaleCode LocaleCode = Enums.LocaleCode.en_US)
                => GetSpaceAllItemsAsync(SpaceId, AuthTicket, LocaleCode).GetAwaiter().GetResult();
            #endregion
        }
    }
}
