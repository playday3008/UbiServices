using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace UbiServices.Others
{
    public class Asset
    {
        /// <summary>
        ///
        /// </summary>
        /// <param name="asset"></param>
        /// <returns></returns>
        public static async Task<byte[]?> GetAssetAsync(string asset)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"https://ubistatic3-a.akamaihd.net/orbit/uplay_launcher_3_0/assets/{asset}");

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

        /// <summary>
        ///
        /// </summary>
        /// <param name="assetpath">For example promotions/promo_config.yml</param>
        /// <returns></returns>
        public static async Task<byte[]?> GetAssetPathAsync(string assetpath)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"https://ubistatic3-a.akamaihd.net/orbit/uplay_launcher_3_0/{assetpath}");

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
        /// <summary>See <see cref="GetAssetAsync"/>.</summary>
        [Obsolete("Use GetAssetAsync instead")]
        public static byte[]? GetAsset(string asset)
            => GetAssetAsync(asset).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetAssetPathAsync"/>.</summary>
        [Obsolete("Use GetAssetPathAsync instead")]
        public static byte[]? GetAssetPath(string assetpath)
            => GetAssetPathAsync(assetpath).GetAwaiter().GetResult();
        #endregion
    }
}
