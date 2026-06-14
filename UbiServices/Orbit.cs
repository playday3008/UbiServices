using System;
using System.Net.Http;

namespace UbiServices
{
    public class Orbit
    {
        public static string? GetFreeGameConfigs(int someId = 0580)
        {
            string URL = $"https://static3.cdn.ubi.com/orbit/uplay_launcher_14_0/free_games/{someId}/free_game_configs.yml";
            using var request = new HttpRequestMessage(HttpMethod.Get, URL);

            try
            {
                using var response = Rest.Client.SendAsync(request).Result;
                var content = response.Content.ReadAsStringAsync().Result;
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

        public static string? TestInternet()
        {
            string URL = $"https://static3.cdn.ubi.com/orbit/uplay_launcher_2_0/test_internet.txt";
            using var request = new HttpRequestMessage(HttpMethod.Get, URL);

            try
            {
                using var response = Rest.Client.SendAsync(request).Result;
                var content = response.Content.ReadAsStringAsync().Result;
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

        public static string? LatestFreeGames()
        {
            string URL = $"https://static3.cdn.ubi.com/orbit/uplay_launcher_14_0/free_games/latest.txt";
            using var request = new HttpRequestMessage(HttpMethod.Get, URL);

            try
            {
                using var response = Rest.Client.SendAsync(request).Result;
                var content = response.Content.ReadAsStringAsync().Result;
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

        public static string? GetPromoConfig()
        {
            string URL = $"https://static3.cdn.ubi.com/orbit/uplay_launcher_3_0/promotions/promo_config.yml";
            using var request = new HttpRequestMessage(HttpMethod.Get, URL);

            try
            {
                using var response = Rest.Client.SendAsync(request).Result;
                var content = response.Content.ReadAsStringAsync().Result;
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

        public static byte[]? GetPatches(string version, string file)
        {
            string URL = $"http://static3.cdn.ubi.com/orbit/releases/{version}/patches/{file}";
            using var request = new HttpRequestMessage(HttpMethod.Get, URL);

            try
            {
                using var response = Rest.Client.SendAsync(request).Result;
                Debug.WriteDebug($"{(int)response.StatusCode} {response.StatusCode} {response.Content.Headers.ContentLength ?? 0} bytes");
                var bytes = response.Content.ReadAsByteArrayAsync().Result;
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
    }
}
