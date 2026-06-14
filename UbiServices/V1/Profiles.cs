using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace UbiServices.Public
{
    public partial class V1
    {
        public static readonly string URL_Profiles = Urls.GetUrl("v1/profiles");

        public static JsonNode? GetConnections(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/connections");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }

        public static JsonNode? BlockUser(string token, string sessionId, string ProfileId, string BlockedProfileId, string SpaceId)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}/{ProfileId}/blocks");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                spaceId = SpaceId,
                profileId = BlockedProfileId
            }), Encoding.UTF8, "application/json");
            return Rest.Post(request);
        }

        public static JsonNode? GetAvatars(string token, string sessionId, string ProfileId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/{ProfileId}/avatars");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }

        public static JsonNode? GetEntitlements(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/me/global/ubiconnect/entitlement/api/entitlements");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }

        public static JsonNode? GetMetaProgression(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/me/global/ubiconnect/economy/api/metaprogression");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }

        public static JsonNode? GetUnits(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/me/global/ubiconnect/economy/api/units");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }

        public static JsonNode? GetTransactions(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/me/global/ubiconnect/economy/api/units/transactions");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }

        public static JsonNode? GetConsents(string token, string sessionId, string UserId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/{UserId}/applications/oauth/clients/consents?offset=0&limit=50");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={token}");
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }
    }
}
