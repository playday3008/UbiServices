using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using UbiServices.Public;
using UbiServices.Records;

namespace UbiServices;

public class Betas
{
    /// <summary>
    /// Get All public Betas
    /// </summary>
    /// <param name="AuthTicket">Ubi Token</param>
    /// <returns>BetasRoot or Null</returns>
    public static async Task<List<BetasRoot>?> GetBetasAsync(string AuthTicket)
    {
        string URL = $"https://beta.ubi.com/api/v1/betas";

        var request = new HttpRequestMessage(HttpMethod.Get, URL);

        request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
        request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

        return await Rest.GetAsync<List<BetasRoot>>(request);
    }

    /// <summary>
    /// Get all Betas from Profile
    /// </summary>
    /// <param name="AuthTicket">Ubi Token</param>
    /// <param name="ProfileId">Profile Id</param>
    /// <returns>BetasProfileRoot or Null</returns>
    public static async Task<BetasProfileRoot?> GetBetasProfileAsync(string AuthTicket, string ProfileId)
    {
        string URL = $"https://beta.ubi.com/api/v1/profiles/{ProfileId}";

        var request = new HttpRequestMessage(HttpMethod.Get, URL);

        request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
        request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

        return await Rest.GetAsync<BetasProfileRoot>(request);
    }

    /// <summary>
    /// Get Beta by BetaCode
    /// </summary>
    /// <param name="AuthTicket">Ubi Token</param>
    /// <param name="BetaCode">Beta Code</param>
    /// <returns>JObject or Null</returns>
    public static async Task<JsonNode?> GetBetasByCodeAsync(string AuthTicket, string BetaCode)
    {
        string URL = $"https://beta.ubi.com/api/v1/{BetaCode}";

        var request = new HttpRequestMessage(HttpMethod.Get, URL);

        request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
        request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

        return await Rest.GetAsync(request);
    }

    /// <summary>
    /// Get phases by BetaCode
    /// </summary>
    /// <param name="AuthTicket">Ubi Token</param>
    /// <param name="BetaCode">Beta Code</param>
    /// <returns>JObject or Null</returns>
    public static async Task<JsonNode?> GetBetasPhasesAsync(string AuthTicket, string BetaCode)
    {
        string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases";

        var request = new HttpRequestMessage(HttpMethod.Get, URL);

        request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
        request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

        return await Rest.GetAsync(request);
    }

    /// <summary>
    /// Get Data from Phase by Id and BetaCode
    /// </summary>
    /// <param name="AuthTicket">Ubi Token</param>
    /// <param name="BetaCode">Beta Code</param>
    /// <param name="PhaseId">Phase Id</param>
    /// <returns>JObject or Null</returns>
    public static async Task<JsonNode?> GetBetasPhaseAsync(string AuthTicket, string BetaCode, string PhaseId)
    {
        string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}";

        var request = new HttpRequestMessage(HttpMethod.Get, URL);

        request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
        request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

        return await Rest.GetAsync(request);
    }

    /// <summary>
    /// Get Playergroups from Phase by ID and BetaCode
    /// </summary>
    /// <param name="AuthTicket">Ubi Token</param>
    /// <param name="BetaCode">Beta Code</param>
    /// <param name="PhaseId">Phase Id</param>
    /// <returns>JObject or Null</returns>
    public static async Task<JsonNode?> GetBetasPhasePlayergroupsAsync(
        string AuthTicket,
        string BetaCode,
        string PhaseId
    )
    {
        string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/playergroups";

        var request = new HttpRequestMessage(HttpMethod.Get, URL);

        request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
        request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

        return await Rest.GetAsync(request);
    }

    /// <summary>
    /// Get Data from Groups by Ids and BetaCode
    /// </summary>
    /// <param name="AuthTicket">Ubi Token</param>
    /// <param name="BetaCode">Beta Code</param>
    /// <param name="PhaseId">Phase Id</param>
    /// <param name="PlayerGroupId">Group Id</param>
    /// <returns>JObject or Null</returns>
    public static async Task<JsonNode?> GetBetasPhasePlayergroupAsync(
        string AuthTicket,
        string BetaCode,
        string PhaseId,
        string PlayerGroupId
    )
    {
        string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/playergroups/{PlayerGroupId}";

        var request = new HttpRequestMessage(HttpMethod.Get, URL);

        request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
        request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

        return await Rest.GetAsync(request);
    }

    /// <summary>
    /// Join the Beta with provided information
    /// </summary>
    /// <param name="AuthTicket">Ubi Token</param>
    /// <param name="BetaCode">Beta Code</param>
    /// <param name="PhaseId">Phase Id</param>
    /// <param name="ProfileId">Profile Id (Same as the token author)</param>
    /// <param name="PlatfromId">Platform Id (usually 1)</param>
    /// <param name="bodyJson">-</param>
    /// <param name="Method">PUT or POST</param>
    /// <returns>JObject or Null</returns>
    public static async Task<JsonNode?> JoinToBetaAsync(
        string AuthTicket,
        string BetaCode,
        string PhaseId,
        string ProfileId,
        string PlatfromId,
        string bodyJson,
        string Method = "POST"
    )
    {
        string URL =
            $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/players/{ProfileId}?platformId={PlatfromId}";
        return await SendBetaRequestAsync(URL, AuthTicket, bodyJson, Method);
    }

    /// <summary>
    /// Join the Beta with provided information
    /// </summary>
    /// <param name="AuthTicket">Ubi Token</param>
    /// <param name="BetaCode">Beta Code</param>
    /// <param name="PhaseId">Phase Id</param>
    /// <param name="PlayerGroupId">Group Id</param>
    /// <param name="ProfileId">Profile Id (Same as the token author)</param>
    /// <param name="PlatfromId">Platform Id (usually 1)</param>
    /// <param name="bodyJson">-</param>
    /// <param name="Method">PUT or POST</param>
    /// <returns>JObject or Null</returns>
    public static async Task<JsonNode?> JoinToBetaGroupAsync(
        string AuthTicket,
        string BetaCode,
        string PhaseId,
        string PlayerGroupId,
        string ProfileId,
        string PlatfromId,
        string bodyJson,
        string Method = "POST"
    )
    {
        string URL =
            $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/players/{ProfileId}/playergroups/{PlayerGroupId}?platformId={PlatfromId}";
        return await SendBetaRequestAsync(URL, AuthTicket, bodyJson, Method);
    }

    /// <summary>
    /// Send Friend Invite the Beta with provided information
    /// </summary>
    /// <param name="AuthTicket">Ubi Token</param>
    /// <param name="BetaCode">Beta Code</param>
    /// <param name="PhaseId">Phase Id</param>
    /// <param name="ProfileId">Profile Id (Same as the token author)</param>
    /// <param name="PlatfromId">Platform Id (usually 1)</param>
    /// <param name="FriendsId">Friend Id</param>
    /// <returns>JObject or Null</returns>
    public static async Task<JsonNode?> PostFriendInviteToBetaAsync(
        string AuthTicket,
        string BetaCode,
        string PhaseId,
        string ProfileId,
        string PlatfromId,
        string FriendsId
    )
    {
        string URL =
            $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/players/{ProfileId}/friends?platformId={PlatfromId}";

        var request = new HttpRequestMessage(HttpMethod.Post, URL);

        request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
        request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

        request.Content = new StringContent(
            "{\"Friends\":[{\"FriendId\":\"" + FriendsId + "\"}]}",
            Encoding.UTF8,
            "application/json"
        );

        return await Rest.PostAsync(request);
    }

    /// <summary>
    /// Send Friend Invite the Beta with provided information
    /// </summary>
    /// <param name="AuthTicket">Ubi Token</param>
    /// <param name="BetaCode">Beta Code</param>
    /// <param name="PhaseId">Phase Id</param>
    /// <param name="PlayerGroupId">Group Id</param>
    /// <param name="ProfileId">Profile Id (Same as the token author)</param>
    /// <param name="PlatfromId">Platform Id (usually 1)</param>
    /// <param name="FriendsId">Friend Id</param>
    /// <returns>JObject or Null</returns>
    public static async Task<JsonNode?> PostFriendInviteToBetaAsync(
        string AuthTicket,
        string BetaCode,
        string PhaseId,
        string PlayerGroupId,
        string ProfileId,
        string PlatfromId,
        string FriendsId
    )
    {
        string URL =
            $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/players/{ProfileId}/playergroups/{PlayerGroupId}/friends?platformId={PlatfromId}";

        var request = new HttpRequestMessage(HttpMethod.Post, URL);

        request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
        request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

        request.Content = new StringContent(
            "{\"Friends\":[{\"FriendId\":\"" + FriendsId + "\"}]}",
            Encoding.UTF8,
            "application/json"
        );

        return await Rest.PostAsync(request);
    }

    /// <summary>
    /// Update user platform choice
    /// </summary>
    /// <param name="AuthTicket">Ubi Token</param>
    /// <param name="ProfileId">Profile Id (Same as the token author)</param>
    /// <param name="BetaCode">Beta Code</param>
    /// <param name="PhaseId">Phase Id</param>
    /// <param name="PlayerGroupId">Can be empty (use "" or String.Empty)</param>
    /// <param name="oldPlatform">Platform Id</param>
    /// <param name="newPlatform">Platform Id</param>
    /// <param name="Method">PUT or POST</param>
    /// <returns>JObject or Null</returns>
    public static async Task<JsonNode?> UpdatePlatformAsync(
        string AuthTicket,
        string ProfileId,
        string BetaCode,
        string PhaseId,
        string PlayerGroupId,
        string oldPlatform,
        string newPlatform,
        string Method = "PUT"
    )
    {
        string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/players/{ProfileId}";

        if (PlayerGroupId != "" || !string.IsNullOrEmpty(PlayerGroupId))
        {
            URL += $"playergroups/{PlayerGroupId}";
        }

        URL += $"?platformId={oldPlatform}&newPlatformId={newPlatform}";

        return await SendBetaRequestAsync(URL, AuthTicket, "{}", Method);
    }

    private static async Task<JsonNode?> SendBetaRequestAsync(
        string url,
        string authTicket,
        string bodyJson,
        string method
    )
    {
        if (method != "PUT" && method != "POST")
            return null;

        var httpMethod = method == "PUT" ? HttpMethod.Put : HttpMethod.Post;
        var request = new HttpRequestMessage(httpMethod, url);
        request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
        request.Headers.TryAddWithoutValidation("Ubi-Ticket", authTicket);
        request.Content = new StringContent(bodyJson, Encoding.UTF8, "application/json");

        return method == "PUT" ? await Rest.PutAsync(request) : await Rest.PostAsync(request);
    }

    #region Deprecated Sync Wrappers
    /// <summary>See <see cref="GetBetasAsync"/>.</summary>
    [Obsolete("Use GetBetasAsync instead")]
    public static List<BetasRoot>? GetBetas(string AuthTicket) => GetBetasAsync(AuthTicket).GetAwaiter().GetResult();

    /// <summary>See <see cref="GetBetasProfileAsync"/>.</summary>
    [Obsolete("Use GetBetasProfileAsync instead")]
    public static BetasProfileRoot? GetBetasProfile(string AuthTicket, string ProfileId) =>
        GetBetasProfileAsync(AuthTicket, ProfileId).GetAwaiter().GetResult();

    /// <summary>See <see cref="GetBetasByCodeAsync"/>.</summary>
    [Obsolete("Use GetBetasByCodeAsync instead")]
    public static JsonNode? GetBetasByCode(string AuthTicket, string BetaCode) =>
        GetBetasByCodeAsync(AuthTicket, BetaCode).GetAwaiter().GetResult();

    /// <summary>See <see cref="GetBetasPhasesAsync"/>.</summary>
    [Obsolete("Use GetBetasPhasesAsync instead")]
    public static JsonNode? GetBetasPhases(string AuthTicket, string BetaCode) =>
        GetBetasPhasesAsync(AuthTicket, BetaCode).GetAwaiter().GetResult();

    /// <summary>See <see cref="GetBetasPhaseAsync"/>.</summary>
    [Obsolete("Use GetBetasPhaseAsync instead")]
    public static JsonNode? GetBetasPhase(string AuthTicket, string BetaCode, string PhaseId) =>
        GetBetasPhaseAsync(AuthTicket, BetaCode, PhaseId).GetAwaiter().GetResult();

    /// <summary>See <see cref="GetBetasPhasePlayergroupsAsync"/>.</summary>
    [Obsolete("Use GetBetasPhasePlayergroupsAsync instead")]
    public static JsonNode? GetBetasPhasePlayergroups(string AuthTicket, string BetaCode, string PhaseId) =>
        GetBetasPhasePlayergroupsAsync(AuthTicket, BetaCode, PhaseId).GetAwaiter().GetResult();

    /// <summary>See <see cref="GetBetasPhasePlayergroupAsync"/>.</summary>
    [Obsolete("Use GetBetasPhasePlayergroupAsync instead")]
    public static JsonNode? GetBetasPhasePlayergroup(
        string AuthTicket,
        string BetaCode,
        string PhaseId,
        string PlayerGroupId
    ) => GetBetasPhasePlayergroupAsync(AuthTicket, BetaCode, PhaseId, PlayerGroupId).GetAwaiter().GetResult();

    /// <summary>See <see cref="JoinToBetaAsync"/>.</summary>
    [Obsolete("Use JoinToBetaAsync instead")]
    public static JsonNode? JoinToBeta(
        string AuthTicket,
        string BetaCode,
        string PhaseId,
        string ProfileId,
        string PlatfromId,
        string bodyJson,
        string Method = "POST"
    ) =>
        JoinToBetaAsync(AuthTicket, BetaCode, PhaseId, ProfileId, PlatfromId, bodyJson, Method)
            .GetAwaiter()
            .GetResult();

    /// <summary>See <see cref="JoinToBetaGroupAsync"/>.</summary>
    [Obsolete("Use JoinToBetaGroupAsync instead")]
    public static JsonNode? JoinToBetaGroup(
        string AuthTicket,
        string BetaCode,
        string PhaseId,
        string PlayerGroupId,
        string ProfileId,
        string PlatfromId,
        string bodyJson,
        string Method = "POST"
    ) =>
        JoinToBetaGroupAsync(AuthTicket, BetaCode, PhaseId, PlayerGroupId, ProfileId, PlatfromId, bodyJson, Method)
            .GetAwaiter()
            .GetResult();

    /// <summary>See <see cref="PostFriendInviteToBetaAsync(string, string, string, string, string, string)"/>.</summary>
    [Obsolete("Use PostFriendInviteToBetaAsync instead")]
    public static JsonNode? PostFriendInviteToBeta(
        string AuthTicket,
        string BetaCode,
        string PhaseId,
        string ProfileId,
        string PlatfromId,
        string FriendsId
    ) =>
        PostFriendInviteToBetaAsync(AuthTicket, BetaCode, PhaseId, ProfileId, PlatfromId, FriendsId)
            .GetAwaiter()
            .GetResult();

    /// <summary>See <see cref="PostFriendInviteToBetaAsync(string, string, string, string, string, string, string)"/>.</summary>
    [Obsolete("Use PostFriendInviteToBetaAsync instead")]
    public static JsonNode? PostFriendInviteToBeta(
        string AuthTicket,
        string BetaCode,
        string PhaseId,
        string PlayerGroupId,
        string ProfileId,
        string PlatfromId,
        string FriendsId
    ) =>
        PostFriendInviteToBetaAsync(AuthTicket, BetaCode, PhaseId, PlayerGroupId, ProfileId, PlatfromId, FriendsId)
            .GetAwaiter()
            .GetResult();

    /// <summary>See <see cref="UpdatePlatformAsync"/>.</summary>
    [Obsolete("Use UpdatePlatformAsync instead")]
    public static JsonNode? UpdatePlatform(
        string AuthTicket,
        string ProfileId,
        string BetaCode,
        string PhaseId,
        string PlayerGroupId,
        string oldPlatform,
        string newPlatform,
        string Method = "PUT"
    ) =>
        UpdatePlatformAsync(AuthTicket, ProfileId, BetaCode, PhaseId, PlayerGroupId, oldPlatform, newPlatform, Method)
            .GetAwaiter()
            .GetResult();
    #endregion
}
