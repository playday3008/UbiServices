using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace UbiServices
{
    public class Orbit
    {
        public static async Task<string?> GetFreeGameConfigsAsync(int someId = 0580)
        {
            string URL = $"https://static3.cdn.ubi.com/orbit/uplay_launcher_14_0/free_games/{someId}/free_game_configs.yml";
            using var request = new HttpRequestMessage(HttpMethod.Get, URL);

            try
            {
                using var response = await Rest.Client.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();
                Debug.WriteDebug($"{(int)response.StatusCode} {response.StatusCode} {content}");
                if (string.IsNullOrEmpty(content)) return null;
                return content;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error");
                InternalEx.WriteEx(ex);
                return null;
            }
        }

        public static async Task<string?> TestInternetAsync()
        {
            string URL = $"https://static3.cdn.ubi.com/orbit/uplay_launcher_2_0/test_internet.txt";
            using var request = new HttpRequestMessage(HttpMethod.Get, URL);

            try
            {
                using var response = await Rest.Client.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();
                Debug.WriteDebug($"{(int)response.StatusCode} {response.StatusCode} {content}");
                if (string.IsNullOrEmpty(content)) return null;
                Console.WriteLine(response.StatusCode);
                return content;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error");
                InternalEx.WriteEx(ex);
                return null;
            }
        }

        public static async Task<string?> LatestFreeGamesAsync()
        {
            string URL = $"https://static3.cdn.ubi.com/orbit/uplay_launcher_14_0/free_games/latest.txt";
            using var request = new HttpRequestMessage(HttpMethod.Get, URL);

            try
            {
                using var response = await Rest.Client.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();
                Debug.WriteDebug($"{(int)response.StatusCode} {response.StatusCode} {content}");
                if (string.IsNullOrEmpty(content)) return null;
                return content;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error");
                InternalEx.WriteEx(ex);
                return null;
            }
        }

        public static async Task<string?> GetPromoConfigAsync()
        {
            string URL = $"https://static3.cdn.ubi.com/orbit/uplay_launcher_3_0/promotions/promo_config.yml";
            using var request = new HttpRequestMessage(HttpMethod.Get, URL);

            try
            {
                using var response = await Rest.Client.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();
                Debug.WriteDebug($"{(int)response.StatusCode} {response.StatusCode} {content}");
                if (string.IsNullOrEmpty(content)) return null;
                return content;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error");
                InternalEx.WriteEx(ex);
                return null;
            }
        }

        public static async Task<byte[]?> GetPatchesAsync(string version, string file)
        {
            string URL = $"http://static3.cdn.ubi.com/orbit/releases/{version}/patches/{file}";
            using var request = new HttpRequestMessage(HttpMethod.Get, URL);

            try
            {
                using var response = await Rest.Client.SendAsync(request);
                Debug.WriteDebug($"{(int)response.StatusCode} {response.StatusCode} {response.Content.Headers.ContentLength ?? 0} bytes");
                var bytes = await response.Content.ReadAsByteArrayAsync();
                if (bytes.Length == 0) return null;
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
        /// <summary>See <see cref="GetFreeGameConfigsAsync"/>.</summary>
        [Obsolete("Use GetFreeGameConfigsAsync instead")]
        public static string? GetFreeGameConfigs(int someId = 0580)
            => GetFreeGameConfigsAsync(someId).GetAwaiter().GetResult();

        /// <summary>See <see cref="TestInternetAsync"/>.</summary>
        [Obsolete("Use TestInternetAsync instead")]
        public static string? TestInternet()
            => TestInternetAsync().GetAwaiter().GetResult();

        /// <summary>See <see cref="LatestFreeGamesAsync"/>.</summary>
        [Obsolete("Use LatestFreeGamesAsync instead")]
        public static string? LatestFreeGames()
            => LatestFreeGamesAsync().GetAwaiter().GetResult();

        /// <summary>See <see cref="GetPromoConfigAsync"/>.</summary>
        [Obsolete("Use GetPromoConfigAsync instead")]
        public static string? GetPromoConfig()
            => GetPromoConfigAsync().GetAwaiter().GetResult();

        /// <summary>See <see cref="GetPatchesAsync"/>.</summary>
        [Obsolete("Use GetPatchesAsync instead")]
        public static byte[]? GetPatches(string version, string file)
            => GetPatchesAsync(version, file).GetAwaiter().GetResult();
        #endregion
    }
}
