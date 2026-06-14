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
            /// Get Space Primary Store
            /// </summary>
            /// <param name="SpaceId">Space Id</param>
            /// <param name="AuthTicket"></param>
            /// <param name="LocaleCode"></param>
            /// <returns>JObject or Null</returns>
            public static async Task<JsonNode?> GetSpacePrimarystoreAsync(string SpaceId, string AuthTicket, Enums.LocaleCode LocaleCode = Enums.LocaleCode.en_US)
            {
                if (!Validations.IdValidation(SpaceId))
                    return null;

                string URL = $"{URL_V1Spaces}{SpaceId}/configs/primarystore";

                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
                request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={AuthTicket}");
                request.Headers.TryAddWithoutValidation("Ubi-localeCode", LocaleCode.ToString().Replace("_", "-"));

                return await Rest.GetAsync(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetSpacePrimarystoreAsync"/>.</summary>
            [Obsolete("Use GetSpacePrimarystoreAsync instead")]
            public static JsonNode? GetSpacePrimarystore(string SpaceId, string AuthTicket, Enums.LocaleCode LocaleCode = Enums.LocaleCode.en_US)
                => GetSpacePrimarystoreAsync(SpaceId, AuthTicket, LocaleCode).GetAwaiter().GetResult();
            #endregion
        }
    }
}
