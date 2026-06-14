using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using UbiServices.Records;

namespace UbiServices.Public
{
    public partial class V3
    {
        public static string AppID = "f68a4bb5-608a-4ff2-8123-be8ef797e0a6";
        public static string UserAgent = "Massgate";
        public static readonly string URL_Session = Urls.GetUrl("v3/profiles/sessions");

        /// <summary>
        /// Login via Email and Password
        /// </summary>
        /// <param name="email">User email</param>
        /// <param name="password">User password</param>
        /// <returns>LoginJson or Null</returns>
        public static LoginJson? Login(string email, string password)
        {
            if (!Validations.EmailValidation(email))
                return null;
            string b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{email}:{password}"));
            return LoginBase64(b64);
        }

        /// <summary>
        /// Login via Base64 mail and password
        /// </summary>
        /// <param name="b64">Base64 of Email:Password</param>
        /// <returns>LoginJson or Null</returns>
        public static LoginJson? LoginBase64(string b64)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, URL_Session);

            request.Headers.TryAddWithoutValidation("Authorization", $"Basic {b64}");
            request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
            request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");
            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            RemMe rem = new()
            {
                RememberMe = true
            };
            request.Content = new StringContent(JsonSerializer.Serialize(rem), Encoding.UTF8, "application/json");

            return Rest.Post<LoginJson>(request);
        }

        /// <summary>
        /// Login via 2FA ticket and Code
        /// </summary>
        /// <param name="tfaTicket">2FA Ticket</param>
        /// <param name="tfaCode">Code from Auth device (mail,google)</param>
        /// <returns>LoginJson or Null</returns>
        public static LoginJson? Login2FA(string tfaTicket, string tfaCode)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, URL_Session);

            request.Headers.TryAddWithoutValidation("Authorization", $"ubi_2fa_v1 t={tfaTicket}");
            request.Headers.TryAddWithoutValidation("Ubi-2FACode", tfaCode);
            request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
            request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");
            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            RemMe rem = new()
            {
                RememberMe = true
            };
            request.Content = new StringContent(JsonSerializer.Serialize(rem), Encoding.UTF8, "application/json");

            return Rest.Post<LoginJson>(request);
        }

        /// <summary>
        /// Login via 2FA ticket and Code Plus Remember Device stuff
        /// </summary>
        /// <param name="tfaTicket">2FA Ticket</param>
        /// <param name="tfaCode">Code from Auth device (mail,google)</param>
        /// <param name="trustedId">Device Id</param>
        /// <param name="TrustedName">Device Name</param>
        /// <returns></returns>
        public static LoginJson? Login2FA_Device(string tfaTicket, string tfaCode, string trustedId, string TrustedName)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, URL_Session);

            request.Headers.TryAddWithoutValidation("Authorization", $"ubi_2fa_v1 t={tfaTicket}");
            request.Headers.TryAddWithoutValidation("ubi-2facode", tfaCode);
            request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
            request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");
            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            RemMe rem = new()
            {
                RememberMe = true,
                TrustedDevice = new()
                {
                    FriendlyName = TrustedName,
                    Id = trustedId
                }
            };
            request.Content = new StringContent(JsonSerializer.Serialize(rem), Encoding.UTF8, "application/json");

            return Rest.Post<LoginJson>(request);
        }

        /// <summary>
        /// Login via Remember Ticket
        /// </summary>
        /// <param name="rememberTicket">Remember Ticket</param>
        /// <returns>LoginJson or Null</returns>
        public static LoginJson? LoginRemember(string rememberTicket)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, URL_Session);

            request.Headers.TryAddWithoutValidation("Authorization", $"rm_v1 t={rememberTicket}");
            request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
            request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");
            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            RemMe rem = new()
            {
                RememberMe = true
            };
            request.Content = new StringContent(JsonSerializer.Serialize(rem), Encoding.UTF8, "application/json");

            return Rest.Post<LoginJson>(request);
        }

        /// <summary>
        /// ReNewing current Token
        /// </summary>
        /// <param name="ticket">Ticket</param>
        /// <param name="session">Session Id</param>
        /// <returns></returns>
        public static LoginJson? LoginRenew(string ticket, string session)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, URL_Session);

            request.Headers.TryAddWithoutValidation("Authorization", $"Ubi_v1 t={ticket}");
            request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
            request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");
            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", session);
            RemMe rem = new()
            {
                RememberMe = true
            };
            request.Content = new StringContent(JsonSerializer.Serialize(rem), Encoding.UTF8, "application/json");

            return Rest.Post<LoginJson>(request);
        }

        /// <summary>
        /// Login via Rem Ticket and Device ticket
        /// </summary>
        /// <param name="rememberTicket">Remember Ticket</param>
        /// <param name="rememberDeviceTicket">Device Ticket</param>
        /// <returns>LoginJson or Null</returns>
        public static LoginJson? LoginRememberDevice(string rememberTicket, string rememberDeviceTicket)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, URL_Session);

            request.Headers.TryAddWithoutValidation("Authorization", $"rm_v1 t={rememberTicket}");
            request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
            request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");
            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Ubi-RememberDeviceTicket", rememberDeviceTicket);
            RemMe rem = new()
            {
                RememberMe = true
            };
            request.Content = new StringContent(JsonSerializer.Serialize(rem), Encoding.UTF8, "application/json");

            return Rest.Post<LoginJson>(request);
        }

        public static LoginJson? LoginB64Device(string b64, string rememberDeviceTicket)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, URL_Session);

            request.Headers.TryAddWithoutValidation("Authorization", $"Basic {b64}");
            request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
            request.Headers.TryAddWithoutValidation("Ubi-RequestedPlatformType", "uplay");
            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Ubi-RememberDeviceTicket", rememberDeviceTicket);
            RemMe rem = new()
            {
                RememberMe = true
            };
            request.Content = new StringContent(JsonSerializer.Serialize(rem), Encoding.UTF8, "application/json");

            return Rest.Post<LoginJson>(request);
        }
    }
}
