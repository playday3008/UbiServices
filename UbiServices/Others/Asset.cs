using System;
using System.Net.Http;

namespace UbiServices.Others
{
    public class Asset
    {
        /// <summary>
        ///
        /// </summary>
        /// <param name="asset"></param>
        /// <returns></returns>
        public static byte[]? GetAsset(string asset)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"https://ubistatic3-a.akamaihd.net/orbit/uplay_launcher_3_0/assets/{asset}");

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

        /// <summary>
        ///
        /// </summary>
        /// <param name="assetpath">For example promotions/promo_config.yml</param>
        /// <returns></returns>
        public static byte[]? GetAssetPath(string assetpath)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"https://ubistatic3-a.akamaihd.net/orbit/uplay_launcher_3_0/{assetpath}");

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
