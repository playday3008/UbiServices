using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using UbiServices.Records;

namespace UbiServices.Public
{
    public partial class V3
    {
        public static readonly string URL_Users = Urls.GetUrl("v3/users/");

        /// <summary>
        /// Get User stuff from Ubi
        /// </summary>
        /// <param name="token">Ubi Token</param>
        /// <param name="sessionId">Session Id</param>
        /// <returns>UsersMe or Null</returns>
        public static UsersMe? GetUsersMe(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Users}me");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get<UsersMe>(request);
        }

        /// <summary>
        /// Get User stuff from Ubi by UserId
        /// </summary>
        /// <param name="token">Ubi Token</param>
        /// <param name="sessionId">Session Id</param>
        /// <param name="UserId">User Id</param>
        /// <param name="fields">Fields Filter</param>
        /// <returns>JObject or Null</returns>
        public static JsonNode? GetUsersMeById(string token, string sessionId, string UserId, List<string> fields)
        {
            string URL = $"{URL_Users}{UserId}";


            if (fields == null || fields.Count == 0)
            {
                //Just normal request should do anything
            }
            else
            {
                var filedscommas = String.Join(",", fields);
                URL += "?fields=" + filedscommas;
            }

            var request = new HttpRequestMessage(HttpMethod.Get, URL);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }

        public static JsonNode? GetRoamingProfiles(string token, string sessionId, string spaceId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Users}me/roamingProfiles?spaceIds={spaceId}");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }

        public static JsonNode? ResetPassword(string token, string sessionId, string EmailAddress)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Users}startResetPassword");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);
            request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                email = EmailAddress
            }), Encoding.UTF8, "application/json");
            return Rest.Post(request);
        }

        /// <summary>
        /// Trying to create a Ubisoft Account
        /// </summary>
        /// <param name="EmailAddress"></param>
        /// <param name="Password"></param>
        /// <param name="DateOfBirth">2000-00-00</param>
        /// <param name="NameOnPlatform"></param>
        /// <param name="Country"></param>
        /// <param name="PreferredLanguage"></param>
        /// <param name="LegalOptinsKey"></param>
        /// <returns></returns>
        public static JsonNode? CreateAccount(string EmailAddress, string Password, string DateOfBirth, string NameOnPlatform, string Country, string PreferredLanguage, string LegalOptinsKey)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Users}validateCreation");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                email = EmailAddress,
                password = Password,
                dateOfBirth = DateOfBirth,
                nameOnPlatform = NameOnPlatform,
                country = Country,
                preferredLanguage = PreferredLanguage,
                legalOptinsKey = LegalOptinsKey
            }), Encoding.UTF8, "application/json");
            return Rest.Post(request);
        }

        public static JsonNode? ActivateAccount(string EmailAddress, string ActivationKey)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Users}completeActivation");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                email = EmailAddress,
                activationKey = ActivationKey
            }), Encoding.UTF8, "application/json");
            return Rest.Post(request);
        }

        public static JsonNode? CreateAccountAfterValidated(string EmailAddress, string Password, string DateOfBirth, string NameOnPlatform, string Country, string PreferredLanguage, string LegalOptinsKey)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, URL_Users.Remove(URL_Users.Length - 1));

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");

            request.Content = new StringContent(JsonSerializer.Serialize(new
            {
                email = EmailAddress,
                password = Password,
                dateOfBirth = DateOfBirth,
                nameOnPlatform = NameOnPlatform,
                country = Country,
                preferredLanguage = PreferredLanguage,
                legalOptinsKey = LegalOptinsKey
            }), Encoding.UTF8, "application/json");
            return Rest.Post(request);
        }

        public static JsonNode? GetProfiles(string token, string sessionId, string UserId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Users}{UserId}/profiles");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }

        public static JsonNode? GetInitialProfiles(string token, string sessionId, string UserId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Users}{UserId}/initialProfiles");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return Rest.Get(request);
        }
    }
}
