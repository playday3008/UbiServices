using System;
using System.Net.Http;
using System.Threading.Tasks;
using UbiServices.Records;

namespace UbiServices.Public
{
    public partial class V2
    {
        public partial class Applications
        {
            public static readonly string URL_V2Applications = Urls.GetUrl("v2/applications/");

            /// <summary>
            /// Get Application Info
            /// </summary>
            /// <param name="ApplicationId">Ubi-AppId</param>
            /// <returns>V2Applications or Null</returns>
            public static async Task<V2Applications?> GetApplicationsAsync(string ApplicationId)
            {
                if (!Validations.IdValidation(ApplicationId))
                    return null;

                string URL = $"{URL_V2Applications}{ApplicationId}";
                var request = new HttpRequestMessage(HttpMethod.Get, URL);

                request.Headers.TryAddWithoutValidation("Ubi-AppId", ApplicationId);

                return await Rest.GetAsync<V2Applications>(request);
            }

            #region Deprecated Sync Wrappers
            /// <summary>See <see cref="GetApplicationsAsync"/>.</summary>
            [Obsolete("Use GetApplicationsAsync instead")]
            public static V2Applications? GetApplications(string ApplicationId)
                => GetApplicationsAsync(ApplicationId).GetAwaiter().GetResult();
            #endregion
        }
    }
}
