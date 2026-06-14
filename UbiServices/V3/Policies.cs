using System.Net.Http;
using System.Text.Json.Nodes;

namespace UbiServices.Public
{
    public partial class V3
    {
        public static readonly string URL_Policies = Urls.GetUrl("v3/policies/");

        public static JsonNode? GetPolicies(string userCountry, string userLocale)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}{userCountry}?languageCode={userLocale}&contentFormat=plain");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);

            return Rest.Get(request);
        }
    }
}
