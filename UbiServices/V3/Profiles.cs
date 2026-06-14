using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace UbiServices.Public
{
    public partial class V3
    {
        public static readonly string URL_Profiles = Urls.GetUrl("v3/profiles/");

        #region Validate
        public static JsonNode? ValidateName(string token, string sessionId, string NewName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}me/validateUpdate");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                nameOnPlatform = NewName
            }), Encoding.UTF8, "application/json");

            return Rest.Post(request);
        }
        public static JsonNode? ValidateGender(string token, string sessionId, string Gender)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}me/validateUpdate");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                gender = Gender
            }), Encoding.UTF8, "application/json");

            return Rest.Post(request);
        }
        public static JsonNode? ValidateFirstName(string token, string sessionId, string FirstName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}me/validateUpdate");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                firstName = FirstName
            }), Encoding.UTF8, "application/json");

            return Rest.Post(request);
        }
        public static JsonNode? ValidateLastName(string token, string sessionId, string LastName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}me/validateUpdate");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                lastName = LastName
            }), Encoding.UTF8, "application/json");

            return Rest.Post(request);
        }
        #endregion
        #region Update
        public static JsonNode? UpdateName(string token, string sessionId, string UserId, string NewName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}{UserId}");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                nameOnPlatform = NewName
            }), Encoding.UTF8, "application/json");

            return Rest.Post(request);
        }

        public static JsonNode? UpdateGender(string token, string sessionId, string UserId, string Gender)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}{UserId}");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                gender = Gender
            }), Encoding.UTF8, "application/json");

            return Rest.Post(request);
        }

        public static JsonNode? UpdateFirstName(string token, string sessionId, string UserId, string FirstName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}{UserId}");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                firstName = FirstName
            }), Encoding.UTF8, "application/json");

            return Rest.Post(request);
        }

        public static JsonNode? UpdateLastName(string token, string sessionId, string UserId, string LastName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}{UserId}");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                lastName = LastName
            }), Encoding.UTF8, "application/json");

            return Rest.Post(request);
        }
        #endregion
        public static JsonNode? GetExternalProfile(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/me/external");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }

        public static JsonNode? GetActionLog(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/me/actionLog?offset=0&limit=10");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }

        public static JsonNode? GetFriends(string token, string sessionId, string ProfileId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/{ProfileId}/friends?locale=en-GB");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }
    }
}
