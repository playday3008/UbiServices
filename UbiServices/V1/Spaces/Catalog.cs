using System;
using System.Net.Http;
using System.Threading.Tasks;
using UbiServices.Records;

namespace UbiServices.Public
{
    public partial class V1
    {
        public partial class Spaces
        {
            /// <summary>
            /// Get Spaces Catalog
            /// </summary>
            /// <param name="token">Ubi Token</param>
            /// <param name="sessionId">Session Id</param>
            /// <param name="defaultOnly">Get the default or not</param>
            /// <param name="offset">Offset where to start from</param>
            /// <param name="limit">Limited number of category</param>
            /// <returns>CatalogRoot or Null</returns>
            public static async Task<CatalogRoot?> GetCatalogAsync(string token, string sessionId, bool defaultOnly = true, uint offset = 0, uint limit = 100)
            {
                if (!Validations.IdValidation(sessionId))
                    return null;

                string URL = $"{URL_V1Spaces}global/ubiconnect/games/api/catalog";

                URL += "?defaultOnly=" + defaultOnly.ToString().ToLower();
                URL += "&offset=" + offset.ToString().ToLower();
                URL += "&limit=" + limit.ToString().ToLower();

                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
                request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
                request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

                return await Rest.GetAsync<CatalogRoot>(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetCatalogAsync"/>.</summary>
            [Obsolete("Use GetCatalogAsync instead")]
            public static CatalogRoot? GetCatalog(string token, string sessionId, bool defaultOnly = true, uint offset = 0, uint limit = 100)
                => GetCatalogAsync(token, sessionId, defaultOnly, offset, limit).GetAwaiter().GetResult();
            #endregion
        }
    }
}
