using System;
using System.Net.Http;
using System.Threading.Tasks;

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
        public static async Task<byte[]?> GetAvatarAsync(string UserId, string size)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"https://ubisoft-avatars.akamaized.net/{UserId}/default_{size}_{size}.png");

            try
            {
                using var response = await Rest.Client.SendAsync(request);
                var bytes = await response.Content.ReadAsByteArrayAsync();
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

        #region Deprecated Sync Wrappers
        /// <summary>See <see cref="GetAvatarAsync"/>.</summary>
        [Obsolete("Use GetAvatarAsync instead")]
        public static byte[]? GetAvatar(string UserId, string size)
            => GetAvatarAsync(UserId, size).GetAwaiter().GetResult();
        #endregion
    }
}
