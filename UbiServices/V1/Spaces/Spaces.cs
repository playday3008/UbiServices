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
            public static readonly string URL_V1Spaces = Urls.GetUrl("v1/spaces/");
            /// <summary>
            /// Get Space Info
            /// </summary>
            /// <param name="SpaceId">Space Id</param>
            /// <returns>V1Spaces or Null</returns>
            public static async Task<V1Spaces?> GetSpacesAsync(string SpaceId)
            {
                if (!Validations.IdValidation(SpaceId))
                    return null;

                string URL = $"{URL_V1Spaces}{SpaceId}";
                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);

                return await Rest.GetAsync<V1Spaces>(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetSpacesAsync"/>.</summary>
            [Obsolete("Use GetSpacesAsync instead")]
            public static V1Spaces? GetSpaces(string SpaceId)
                => GetSpacesAsync(SpaceId).GetAwaiter().GetResult();
            #endregion
        }
    }
}
