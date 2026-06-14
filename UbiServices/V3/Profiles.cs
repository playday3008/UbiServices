using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace UbiServices.Public
{
    public partial class V3
    {
        public static readonly string URL_Profiles = Urls.GetUrl("v3/profiles/");

        #region Validate
        public static async Task<JsonNode?> ValidateNameAsync(string token, string sessionId, string NewName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}me/validateUpdate");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                nameOnPlatform = NewName
            }), Encoding.UTF8, "application/json");

            return await Rest.PostAsync(request);
        }
        public static async Task<JsonNode?> ValidateGenderAsync(string token, string sessionId, string Gender)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}me/validateUpdate");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                gender = Gender
            }), Encoding.UTF8, "application/json");

            return await Rest.PostAsync(request);
        }
        public static async Task<JsonNode?> ValidateFirstNameAsync(string token, string sessionId, string FirstName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}me/validateUpdate");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                firstName = FirstName
            }), Encoding.UTF8, "application/json");

            return await Rest.PostAsync(request);
        }
        public static async Task<JsonNode?> ValidateLastNameAsync(string token, string sessionId, string LastName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}me/validateUpdate");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                lastName = LastName
            }), Encoding.UTF8, "application/json");

            return await Rest.PostAsync(request);
        }
        #endregion
        #region Update
        public static async Task<JsonNode?> UpdateNameAsync(string token, string sessionId, string UserId, string NewName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}{UserId}");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                nameOnPlatform = NewName
            }), Encoding.UTF8, "application/json");

            return await Rest.PostAsync(request);
        }

        public static async Task<JsonNode?> UpdateGenderAsync(string token, string sessionId, string UserId, string Gender)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}{UserId}");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                gender = Gender
            }), Encoding.UTF8, "application/json");

            return await Rest.PostAsync(request);
        }

        public static async Task<JsonNode?> UpdateFirstNameAsync(string token, string sessionId, string UserId, string FirstName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}{UserId}");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                firstName = FirstName
            }), Encoding.UTF8, "application/json");

            return await Rest.PostAsync(request);
        }

        public static async Task<JsonNode?> UpdateLastNameAsync(string token, string sessionId, string UserId, string LastName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Profiles}{UserId}");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                lastName = LastName
            }), Encoding.UTF8, "application/json");

            return await Rest.PostAsync(request);
        }
        #endregion
        public static async Task<JsonNode?> GetExternalProfileAsync(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/me/external");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        public static async Task<JsonNode?> GetActionLogAsync(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/me/actionLog?offset=0&limit=10");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        public static async Task<JsonNode?> GetFriendsAsync(string token, string sessionId, string ProfileId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Profiles}/{ProfileId}/friends?locale=en-GB");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        #region Deprecated Sync Wrappers
        /// <summary>See <see cref="ValidateNameAsync"/>.</summary>
        [Obsolete("Use ValidateNameAsync instead")]
        public static JsonNode? ValidateName(string token, string sessionId, string NewName)
            => ValidateNameAsync(token, sessionId, NewName).GetAwaiter().GetResult();

        /// <summary>See <see cref="ValidateGenderAsync"/>.</summary>
        [Obsolete("Use ValidateGenderAsync instead")]
        public static JsonNode? ValidateGender(string token, string sessionId, string Gender)
            => ValidateGenderAsync(token, sessionId, Gender).GetAwaiter().GetResult();

        /// <summary>See <see cref="ValidateFirstNameAsync"/>.</summary>
        [Obsolete("Use ValidateFirstNameAsync instead")]
        public static JsonNode? ValidateFirstName(string token, string sessionId, string FirstName)
            => ValidateFirstNameAsync(token, sessionId, FirstName).GetAwaiter().GetResult();

        /// <summary>See <see cref="ValidateLastNameAsync"/>.</summary>
        [Obsolete("Use ValidateLastNameAsync instead")]
        public static JsonNode? ValidateLastName(string token, string sessionId, string LastName)
            => ValidateLastNameAsync(token, sessionId, LastName).GetAwaiter().GetResult();

        /// <summary>See <see cref="UpdateNameAsync"/>.</summary>
        [Obsolete("Use UpdateNameAsync instead")]
        public static JsonNode? UpdateName(string token, string sessionId, string UserId, string NewName)
            => UpdateNameAsync(token, sessionId, UserId, NewName).GetAwaiter().GetResult();

        /// <summary>See <see cref="UpdateGenderAsync"/>.</summary>
        [Obsolete("Use UpdateGenderAsync instead")]
        public static JsonNode? UpdateGender(string token, string sessionId, string UserId, string Gender)
            => UpdateGenderAsync(token, sessionId, UserId, Gender).GetAwaiter().GetResult();

        /// <summary>See <see cref="UpdateFirstNameAsync"/>.</summary>
        [Obsolete("Use UpdateFirstNameAsync instead")]
        public static JsonNode? UpdateFirstName(string token, string sessionId, string UserId, string FirstName)
            => UpdateFirstNameAsync(token, sessionId, UserId, FirstName).GetAwaiter().GetResult();

        /// <summary>See <see cref="UpdateLastNameAsync"/>.</summary>
        [Obsolete("Use UpdateLastNameAsync instead")]
        public static JsonNode? UpdateLastName(string token, string sessionId, string UserId, string LastName)
            => UpdateLastNameAsync(token, sessionId, UserId, LastName).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetExternalProfileAsync"/>.</summary>
        [Obsolete("Use GetExternalProfileAsync instead")]
        public static JsonNode? GetExternalProfile(string token, string sessionId)
            => GetExternalProfileAsync(token, sessionId).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetActionLogAsync"/>.</summary>
        [Obsolete("Use GetActionLogAsync instead")]
        public static JsonNode? GetActionLog(string token, string sessionId)
            => GetActionLogAsync(token, sessionId).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetFriendsAsync"/>.</summary>
        [Obsolete("Use GetFriendsAsync instead")]
        public static JsonNode? GetFriends(string token, string sessionId, string ProfileId)
            => GetFriendsAsync(token, sessionId, ProfileId).GetAwaiter().GetResult();
        #endregion
    }
}
