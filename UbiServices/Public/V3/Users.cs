using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using UbiServices.Records;

namespace UbiServices.Public;

public partial class V3
{
    public static readonly string URL_Users = Urls.GetUrl("v3/users/");

    /// <summary>
    /// Get User stuff from Ubi
    /// </summary>
    /// <param name="token">Ubi Token</param>
    /// <param name="sessionId">Session Id</param>
    /// <returns>UsersMe or Null</returns>
    public static async Task<UsersMe?> GetUsersMeAsync(string token, string sessionId)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Users}me");

        request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
        request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
        request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

        return await Rest.GetAsync<UsersMe>(request);
    }

    /// <summary>
    /// Get User stuff from Ubi by UserId
    /// </summary>
    /// <param name="token">Ubi Token</param>
    /// <param name="sessionId">Session Id</param>
    /// <param name="UserId">User Id</param>
    /// <param name="fields">Fields Filter</param>
    /// <returns>JObject or Null</returns>
    public static async Task<JsonNode?> GetUsersMeByIdAsync(
        string token,
        string sessionId,
        string UserId,
        List<string> fields
    )
    {
        string URL = $"{URL_Users}{UserId}";

        if (fields.Count == 0)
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

        return await Rest.GetAsync(request);
    }

    public static async Task<JsonNode?> GetRoamingProfilesAsync(string token, string sessionId, string spaceId)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Users}me/roamingProfiles?spaceIds={spaceId}");

        request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
        request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
        request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

        return await Rest.GetAsync(request);
    }

    public static async Task<JsonNode?> ResetPasswordAsync(string token, string sessionId, string EmailAddress)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Users}startResetPassword");

        request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
        request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
        request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);
        request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");

        request.Content = new StringContent(
            JsonSerializer.Serialize(new { email = EmailAddress }),
            Encoding.UTF8,
            "application/json"
        );
        return await Rest.PostAsync(request);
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
    public static async Task<JsonNode?> CreateAccountAsync(
        string EmailAddress,
        string Password,
        string DateOfBirth,
        string NameOnPlatform,
        string Country,
        string PreferredLanguage,
        string LegalOptinsKey
    )
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Users}validateCreation");

        request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
        request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");

        request.Content = new StringContent(
            JsonSerializer.Serialize(
                new
                {
                    email = EmailAddress,
                    password = Password,
                    dateOfBirth = DateOfBirth,
                    nameOnPlatform = NameOnPlatform,
                    country = Country,
                    preferredLanguage = PreferredLanguage,
                    legalOptinsKey = LegalOptinsKey,
                }
            ),
            Encoding.UTF8,
            "application/json"
        );
        return await Rest.PostAsync(request);
    }

    public static async Task<JsonNode?> ActivateAccountAsync(string EmailAddress, string ActivationKey)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{URL_Users}completeActivation");

        request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
        request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");

        request.Content = new StringContent(
            JsonSerializer.Serialize(new { email = EmailAddress, activationKey = ActivationKey }),
            Encoding.UTF8,
            "application/json"
        );
        return await Rest.PostAsync(request);
    }

    public static async Task<JsonNode?> CreateAccountAfterValidatedAsync(
        string EmailAddress,
        string Password,
        string DateOfBirth,
        string NameOnPlatform,
        string Country,
        string PreferredLanguage,
        string LegalOptinsKey
    )
    {
        var request = new HttpRequestMessage(HttpMethod.Post, URL_Users.Remove(URL_Users.Length - 1));

        request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
        request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");

        request.Content = new StringContent(
            JsonSerializer.Serialize(
                new
                {
                    email = EmailAddress,
                    password = Password,
                    dateOfBirth = DateOfBirth,
                    nameOnPlatform = NameOnPlatform,
                    country = Country,
                    preferredLanguage = PreferredLanguage,
                    legalOptinsKey = LegalOptinsKey,
                }
            ),
            Encoding.UTF8,
            "application/json"
        );
        return await Rest.PostAsync(request);
    }

    public static async Task<JsonNode?> GetProfilesAsync(string token, string sessionId, string UserId)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Users}{UserId}/profiles");

        request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
        request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
        request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

        return await Rest.GetAsync(request);
    }

    public static async Task<JsonNode?> GetInitialProfilesAsync(string token, string sessionId, string UserId)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"{URL_Users}{UserId}/initialProfiles");

        request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
        request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
        request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

        return await Rest.GetAsync(request);
    }

    #region Deprecated Sync Wrappers
    /// <summary>See <see cref="GetUsersMeAsync"/>.</summary>
    [Obsolete("Use GetUsersMeAsync instead")]
    public static UsersMe? GetUsersMe(string token, string sessionId) =>
        GetUsersMeAsync(token, sessionId).GetAwaiter().GetResult();

    /// <summary>See <see cref="GetUsersMeByIdAsync"/>.</summary>
    [Obsolete("Use GetUsersMeByIdAsync instead")]
    public static JsonNode? GetUsersMeById(string token, string sessionId, string UserId, List<string> fields) =>
        GetUsersMeByIdAsync(token, sessionId, UserId, fields).GetAwaiter().GetResult();

    /// <summary>See <see cref="GetRoamingProfilesAsync"/>.</summary>
    [Obsolete("Use GetRoamingProfilesAsync instead")]
    public static JsonNode? GetRoamingProfiles(string token, string sessionId, string spaceId) =>
        GetRoamingProfilesAsync(token, sessionId, spaceId).GetAwaiter().GetResult();

    /// <summary>See <see cref="ResetPasswordAsync"/>.</summary>
    [Obsolete("Use ResetPasswordAsync instead")]
    public static JsonNode? ResetPassword(string token, string sessionId, string EmailAddress) =>
        ResetPasswordAsync(token, sessionId, EmailAddress).GetAwaiter().GetResult();

    /// <summary>See <see cref="CreateAccountAsync"/>.</summary>
    [Obsolete("Use CreateAccountAsync instead")]
    public static JsonNode? CreateAccount(
        string EmailAddress,
        string Password,
        string DateOfBirth,
        string NameOnPlatform,
        string Country,
        string PreferredLanguage,
        string LegalOptinsKey
    ) =>
        CreateAccountAsync(
                EmailAddress,
                Password,
                DateOfBirth,
                NameOnPlatform,
                Country,
                PreferredLanguage,
                LegalOptinsKey
            )
            .GetAwaiter()
            .GetResult();

    /// <summary>See <see cref="ActivateAccountAsync"/>.</summary>
    [Obsolete("Use ActivateAccountAsync instead")]
    public static JsonNode? ActivateAccount(string EmailAddress, string ActivationKey) =>
        ActivateAccountAsync(EmailAddress, ActivationKey).GetAwaiter().GetResult();

    /// <summary>See <see cref="CreateAccountAfterValidatedAsync"/>.</summary>
    [Obsolete("Use CreateAccountAfterValidatedAsync instead")]
    public static JsonNode? CreateAccountAfterValidated(
        string EmailAddress,
        string Password,
        string DateOfBirth,
        string NameOnPlatform,
        string Country,
        string PreferredLanguage,
        string LegalOptinsKey
    ) =>
        CreateAccountAfterValidatedAsync(
                EmailAddress,
                Password,
                DateOfBirth,
                NameOnPlatform,
                Country,
                PreferredLanguage,
                LegalOptinsKey
            )
            .GetAwaiter()
            .GetResult();

    /// <summary>See <see cref="GetProfilesAsync"/>.</summary>
    [Obsolete("Use GetProfilesAsync instead")]
    public static JsonNode? GetProfiles(string token, string sessionId, string UserId) =>
        GetProfilesAsync(token, sessionId, UserId).GetAwaiter().GetResult();

    /// <summary>See <see cref="GetInitialProfilesAsync"/>.</summary>
    [Obsolete("Use GetInitialProfilesAsync instead")]
    public static JsonNode? GetInitialProfiles(string token, string sessionId, string UserId) =>
        GetInitialProfilesAsync(token, sessionId, UserId).GetAwaiter().GetResult();
    #endregion
}
