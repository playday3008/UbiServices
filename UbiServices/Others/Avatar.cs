using System;
using System.Net.Http;

namespace UbiServices.Others
{
    public class Avatar
    {
        /// <summary>
        /// Get Avatar
        /// </summary>
        /// <param name="UserId">User Id</param>
        /// <param name="size">256</param>
        /// <returns>Byte Array or null</returns>
        public static byte[]? GetAvatar(string UserId, string size)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"https://ubisoft-avatars.akamaized.net/{UserId}/default_{size}_{size}.png");

            try
            {
                using var response = Rest.Client.SendAsync(request).Result;
                var bytes = response.Content.ReadAsByteArrayAsync().Result;
                if (bytes.Length == 0) return null;
                Console.WriteLine(response.StatusCode);
                return bytes;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error");
                InternalEx.WriteEx(ex);
                return null;
            }
        }
    }
}
