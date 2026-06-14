using System.Text.Json;
using System.Text.Json.Nodes;
using RestSharp;

namespace UbiServices.Public
{
    public partial class V3
    {
        public static readonly string URL_Profiles = Urls.GetUrl("v3/profiles/");

        #region Validate
        public static JsonNode? ValidateName(string token, string sessionId, string NewName)
        {
            var client = new RestClient($"{URL_Profiles}me/validateUpdate");
            var request = new RestRequest();

            request.AddHeader("Ubi-AppId", AppID);
            request.AddHeader("Authorization", "Ubi_v1 t=" + token);
            request.AddHeader("Ubi-SessionId", sessionId);

            request.AddBody(JsonSerializer.Serialize(new
            {
                nameOnPlatform = NewName
            }));

            return Rest.Post(client, request);
        }
        public static JsonNode? ValidateGender(string token, string sessionId, string Gender)
        {
            var client = new RestClient($"{URL_Profiles}me/validateUpdate");
            var request = new RestRequest();

            request.AddHeader("Ubi-AppId", AppID);
            request.AddHeader("Authorization", "Ubi_v1 t=" + token);
            request.AddHeader("Ubi-SessionId", sessionId);

            request.AddBody(JsonSerializer.Serialize(new
            {
                gender = Gender
            }));

            return Rest.Post(client, request);
        }
        public static JsonNode? ValidateFirstName(string token, string sessionId, string FirstName)
        {
            var client = new RestClient($"{URL_Profiles}me/validateUpdate");
            var request = new RestRequest();

            request.AddHeader("Ubi-AppId", AppID);
            request.AddHeader("Authorization", "Ubi_v1 t=" + token);
            request.AddHeader("Ubi-SessionId", sessionId);

            request.AddBody(JsonSerializer.Serialize(new
            {
                firstName = FirstName
            }));

            return Rest.Post(client, request);
        }
        public static JsonNode? ValidateLastName(string token, string sessionId, string LastName)
        {
            var client = new RestClient($"{URL_Profiles}me/validateUpdate");
            var request = new RestRequest();

            request.AddHeader("Ubi-AppId", AppID);
            request.AddHeader("Authorization", "Ubi_v1 t=" + token);
            request.AddHeader("Ubi-SessionId", sessionId);

            request.AddBody(JsonSerializer.Serialize(new
            {
                lastName = LastName
            }));

            return Rest.Post(client, request);
        }
        #endregion
        #region Update
        public static JsonNode? UpdateName(string token, string sessionId, string UserId, string NewName)
        {
            var client = new RestClient($"{URL_Profiles}{UserId}");
            var request = new RestRequest();

            request.AddHeader("Ubi-AppId", AppID);
            request.AddHeader("Authorization", "Ubi_v1 t=" + token);
            request.AddHeader("Ubi-SessionId", sessionId);

            request.AddBody(JsonSerializer.Serialize(new
            {
                nameOnPlatform = NewName
            }));

            return Rest.Post(client, request);
        }

        public static JsonNode? UpdateGender(string token, string sessionId, string UserId, string Gender)
        {
            var client = new RestClient($"{URL_Profiles}{UserId}");
            var request = new RestRequest();

            request.AddHeader("Ubi-AppId", AppID);
            request.AddHeader("Authorization", "Ubi_v1 t=" + token);
            request.AddHeader("Ubi-SessionId", sessionId);

            request.AddBody(JsonSerializer.Serialize(new
            {
                gender = Gender
            }));

            return Rest.Post(client, request);
        }

        public static JsonNode? UpdateFirstName(string token, string sessionId, string UserId, string FirstName)
        {
            var client = new RestClient($"{URL_Profiles}{UserId}");
            var request = new RestRequest();

            request.AddHeader("Ubi-AppId", AppID);
            request.AddHeader("Authorization", "Ubi_v1 t=" + token);
            request.AddHeader("Ubi-SessionId", sessionId);

            request.AddBody(JsonSerializer.Serialize(new
            {
                firstName = FirstName
            }));

            return Rest.Post(client, request);
        }

        public static JsonNode? UpdateLastName(string token, string sessionId, string UserId, string LastName)
        {
            var client = new RestClient($"{URL_Profiles}{UserId}");
            var request = new RestRequest();

            request.AddHeader("Ubi-AppId", AppID);
            request.AddHeader("Authorization", "Ubi_v1 t=" + token);
            request.AddHeader("Ubi-SessionId", sessionId);

            request.AddBody(JsonSerializer.Serialize(new
            {
                lastName = LastName
            }));

            return Rest.Post(client, request);
        }
        #endregion
        public static JsonNode? GetExternalProfile(string token, string sessionId)
        {
            var client = new RestClient($"{URL_Profiles}/me/external");
            var request = new RestRequest();

            request.AddHeader("Ubi-AppId", AppID);
            request.AddHeader("Authorization", "Ubi_v1 t=" + token);
            request.AddHeader("Ubi-SessionId", sessionId);

            return Rest.Get(client, request);
        }

        public static JsonNode? GetActionLog(string token, string sessionId)
        {
            var client = new RestClient($"{URL_Profiles}/me/actionLog?offset=0&limit=10");
            var request = new RestRequest();

            request.AddHeader("Ubi-AppId", AppID);
            request.AddHeader("Authorization", "Ubi_v1 t=" + token);
            request.AddHeader("Ubi-SessionId", sessionId);

            return Rest.Get(client, request);
        }

        public static JsonNode? GetFriends(string token, string sessionId, string ProfileId)
        {
            var client = new RestClient($"{URL_Profiles}/{ProfileId}/friends?locale=en-GB");
            var request = new RestRequest();

            request.AddHeader("Ubi-AppId", AppID);
            request.AddHeader("Authorization", "Ubi_v1 t=" + token);
            request.AddHeader("Ubi-SessionId", sessionId);

            return Rest.Get(client, request);
        }
    }
}
