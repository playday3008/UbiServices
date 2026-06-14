using System;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace UbiServices.Public
{
    public partial class V3
    {
        public static readonly string URL_Devices = Urls.GetUrl("v3/profiles/me/trusteddevices");

        /// <summary>
        /// Get Trusted Devices
        /// </summary>
        /// <param name="token">UbiV1 Token</param>
        /// <param name="sessionId">Session Id</param>
        /// <returns>JObject or Null</returns>
        public static async Task<JsonNode?> GetTrustedDevicesAsync(string token, string sessionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, URL_Devices);

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.GetAsync(request);
        }

        /// <summary>
        /// Update Trusted Device with an new Name
        /// </summary>
        /// <param name="token">UbiV1 Token</param>
        /// <param name="sessionId">Session Id</param>
        /// <param name="deviceId">Device Id</param>
        /// <param name="DeviceName">New Device Name</param>
        /// <returns>JObject or Null</returns>
        public static async Task<JsonNode?> UpdateTrustedDevicesAsync(string token, string sessionId, string deviceId, string DeviceName)
        {
            var request = new HttpRequestMessage(HttpMethod.Put, URL_Devices + $"/{deviceId}");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);
            var rem = new
            {
                friendlyName = DeviceName
            };
            request.Content = new StringContent(JsonSerializer.Serialize(rem), Encoding.UTF8, "application/json");

            return await Rest.PutAsync(request);
        }

        /// <summary>
        /// [WARN] It will delete Trusted Device!
        /// </summary>
        /// <param name="token">UbiV1 Token</param>
        /// <param name="sessionId">Session Id</param>
        /// <param name="deviceId">Device Id</param>
        /// <returns>StatusCode or Null</returns>
        public static async Task<HttpStatusCode?> DeleteTrustedDevicesAsync(string token, string sessionId, string deviceId)
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, URL_Devices + $"/{deviceId}");

            request.Headers.TryAddWithoutValidation("Ubi-AppId", AppID);
            request.Headers.TryAddWithoutValidation("Authorization", "Ubi_v1 t=" + token);
            request.Headers.TryAddWithoutValidation("Ubi-SessionId", sessionId);

            return await Rest.DeleteAsync(request);
        }

        /// <summary>
        /// Generating Device ID from Device Name
        /// </summary>
        /// <param name="DeviceName">Device Name</param>
        /// <returns></returns>
        public static string GenerateDeviceId(string DeviceName)
        {
            var data = Encoding.UTF8.GetBytes(DeviceName);
            // key
            var key = Encoding.UTF8.GetBytes("UbiServices");

            // Create HMAC-MD5 Algorithm;
            var hmac = new HMACMD5(key);

            // Compute hash.
            var hashBytes = hmac.ComputeHash(data);

            // Convert to HEX string.
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }

        #region Deprecated Sync Wrappers
        /// <summary>See <see cref="GetTrustedDevicesAsync"/>.</summary>
        [Obsolete("Use GetTrustedDevicesAsync instead")]
        public static JsonNode? GetTrustedDevices(string token, string sessionId)
            => GetTrustedDevicesAsync(token, sessionId).GetAwaiter().GetResult();

        /// <summary>See <see cref="UpdateTrustedDevicesAsync"/>.</summary>
        [Obsolete("Use UpdateTrustedDevicesAsync instead")]
        public static JsonNode? UpdateTrustedDevices(string token, string sessionId, string deviceId, string DeviceName)
            => UpdateTrustedDevicesAsync(token, sessionId, deviceId, DeviceName).GetAwaiter().GetResult();

        /// <summary>See <see cref="DeleteTrustedDevicesAsync"/>.</summary>
        [Obsolete("Use DeleteTrustedDevicesAsync instead")]
        public static HttpStatusCode? DeleteTrustedDevices(string token, string sessionId, string deviceId)
            => DeleteTrustedDevicesAsync(token, sessionId, deviceId).GetAwaiter().GetResult();
        #endregion
    }
}
