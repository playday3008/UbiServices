using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;
using UbiServices.Public;
using UbiServices.Records;

namespace UbiServices
{
    public class Betas
    {
        /// <summary>
        /// Get All public Betas
        /// </summary>
        /// <param name="AuthTicket">Ubi Token</param>
        /// <returns>BetasRoot or Null</returns>
        public static List<BetasRoot>? GetBetas(string AuthTicket)
        {
            string URL = $"https://beta.ubi.com/api/v1/betas";

            var request = new HttpRequestMessage(HttpMethod.Get, URL);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

            return Rest.Get<List<BetasRoot>>(request);
        }

        /// <summary>
        /// Get all Betas from Profile
        /// </summary>
        /// <param name="AuthTicket">Ubi Token</param>
        /// <param name="ProfileId">Profile Id</param>
        /// <returns>BetasProfileRoot or Null</returns>
        public static BetasProfileRoot? GetBetasProfile(string AuthTicket, string ProfileId)
        {
            string URL = $"https://beta.ubi.com/api/v1/profiles/{ProfileId}";

            var request = new HttpRequestMessage(HttpMethod.Get, URL);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

            return Rest.Get<BetasProfileRoot>(request);
        }

        /// <summary>
        /// Get Beta by BetaCode
        /// </summary>
        /// <param name="AuthTicket">Ubi Token</param>
        /// <param name="BetaCode">Beta Code</param>
        /// <returns>JObject or Null</returns>
        public static JsonNode? GetBetasByCode(string AuthTicket, string BetaCode)
        {
            string URL = $"https://beta.ubi.com/api/v1/{BetaCode}";

            var request = new HttpRequestMessage(HttpMethod.Get, URL);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

            return Rest.Get(request);
        }

        /// <summary>
        /// Get phases by BetaCode
        /// </summary>
        /// <param name="AuthTicket">Ubi Token</param>
        /// <param name="BetaCode">Beta Code</param>
        /// <returns>JObject or Null</returns>
        public static JsonNode? GetBetasPhases(string AuthTicket, string BetaCode)
        {
            string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases";

            var request = new HttpRequestMessage(HttpMethod.Get, URL);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

            return Rest.Get(request);
        }

        /// <summary>
        /// Get Data from Phase by Id and BetaCode
        /// </summary>
        /// <param name="AuthTicket">Ubi Token</param>
        /// <param name="BetaCode">Beta Code</param>
        /// <param name="PhaseId">Phase Id</param>
        /// <returns>JObject or Null</returns>
        public static JsonNode? GetBetasPhase(string AuthTicket, string BetaCode, string PhaseId)
        {
            string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}";

            var request = new HttpRequestMessage(HttpMethod.Get, URL);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

            return Rest.Get(request);
        }

        /// <summary>
        /// Get Playergroups from Phase by ID and BetaCode
        /// </summary>
        /// <param name="AuthTicket">Ubi Token</param>
        /// <param name="BetaCode">Beta Code</param>
        /// <param name="PhaseId">Phase Id</param>
        /// <returns>JObject or Null</returns>
        public static JsonNode? GetBetasPhasePlayergroups(string AuthTicket, string BetaCode, string PhaseId)
        {
            string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/playergroups";

            var request = new HttpRequestMessage(HttpMethod.Get, URL);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

            return Rest.Get(request);
        }

        /// <summary>
        /// Get Data from Groups by Ids and BetaCode
        /// </summary>
        /// <param name="AuthTicket">Ubi Token</param>
        /// <param name="BetaCode">Beta Code</param>
        /// <param name="PhaseId">Phase Id</param>
        /// <param name="PlayerGroupId">Group Id</param>
        /// <returns>JObject or Null</returns>
        public static JsonNode? GetBetasPhasePlayergroup(string AuthTicket, string BetaCode, string PhaseId, string PlayerGroupId)
        {
            string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/playergroups/{PlayerGroupId}";

            var request = new HttpRequestMessage(HttpMethod.Get, URL);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

            return Rest.Get(request);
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
        public static JsonNode? JoinToBeta(string AuthTicket, string BetaCode, string PhaseId, string ProfileId, string PlatfromId, string bodyJson, string Method = "POST")
        {
            string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/players/{ProfileId}?platformId={PlatfromId}";
            return SendBetaRequest(URL, AuthTicket, bodyJson, Method);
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
        public static JsonNode? JoinToBetaGroup(string AuthTicket, string BetaCode, string PhaseId, string PlayerGroupId, string ProfileId, string PlatfromId, string bodyJson, string Method = "POST")
        {
            string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/players/{ProfileId}/playergroups/{PlayerGroupId}?platformId={PlatfromId}";
            return SendBetaRequest(URL, AuthTicket, bodyJson, Method);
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
        public static JsonNode? PostFriendInviteToBeta(string AuthTicket, string BetaCode, string PhaseId, string ProfileId, string PlatfromId, string FriendsId)
        {
            string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/players/{ProfileId}/friends?platformId={PlatfromId}";

            var request = new HttpRequestMessage(HttpMethod.Post, URL);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

            request.Content = new StringContent("{\"Friends\":[{\"FriendId\":\"" + FriendsId + "\"}]}", Encoding.UTF8, "application/json");

            return Rest.Post(request);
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
        public static JsonNode? PostFriendInviteToBeta(string AuthTicket, string BetaCode, string PhaseId, string PlayerGroupId, string ProfileId, string PlatfromId, string FriendsId)
        {
            string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/players/{ProfileId}/playergroups/{PlayerGroupId}/friends?platformId={PlatfromId}";

            var request = new HttpRequestMessage(HttpMethod.Post, URL);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Ubi-Ticket", AuthTicket);

            request.Content = new StringContent("{\"Friends\":[{\"FriendId\":\"" + FriendsId + "\"}]}", Encoding.UTF8, "application/json");

            return Rest.Post(request);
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
        public static JsonNode? UpdatePlatform(string AuthTicket, string ProfileId, string BetaCode, string PhaseId, string PlayerGroupId, string oldPlatform, string newPlatform, string Method = "PUT")
        {
            string URL = $"https://beta.ubi.com/api/v1/{BetaCode}/phases/{PhaseId}/players/{ProfileId}";

            if (PlayerGroupId != "" || !string.IsNullOrEmpty(PlayerGroupId))
            {
                URL += $"playergroups/{PlayerGroupId}";
            }

            URL += $"?platformId={oldPlatform}&newPlatformId={newPlatform}";

            return SendBetaRequest(URL, AuthTicket, "{}", Method);
        }

        private static JsonNode? SendBetaRequest(string url, string authTicket, string bodyJson, string method)
        {
            if (method != "PUT" && method != "POST") return null;

            var httpMethod = method == "PUT" ? HttpMethod.Put : HttpMethod.Post;
            var request = new HttpRequestMessage(httpMethod, url);
            request.Headers.TryAddWithoutValidation("Ubi-AppId", V3.AppID);
            request.Headers.TryAddWithoutValidation("Ubi-Ticket", authTicket);
            request.Content = new StringContent(bodyJson, Encoding.UTF8, "application/json");

            return method == "PUT" ? Rest.Put(request) : Rest.Post(request);
        }
    }
}
