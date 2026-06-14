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
            /// Get News from Space
            /// </summary>
            /// <param name="SpaceId">Space Id</param>
            /// <param name="LocaleCode"></param>
            /// <returns>JObject or Null</returns>
            public static async Task<JsonNode?> GetNewsAsync(string SpaceId, Enums.LocaleCode LocaleCode = Enums.LocaleCode.en_US)
            {
                if (!Validations.IdValidation(SpaceId))
                    return null;

                string URL = $"{URL_V1Spaces}/news?spaceId={SpaceId}";
                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
                request.Headers.TryAddWithoutValidation("Ubi-localeCode", LocaleCode.ToString().Replace("_", "-"));

                return await Rest.GetAsync(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetNewsAsync"/>.</summary>
            [Obsolete("Use GetNewsAsync instead")]
            public static JsonNode? GetNews(string SpaceId, Enums.LocaleCode LocaleCode = Enums.LocaleCode.en_US)
                => GetNewsAsync(SpaceId, LocaleCode).GetAwaiter().GetResult();
            #endregion
        }
    }
}
