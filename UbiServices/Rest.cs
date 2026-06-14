using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace UbiServices
{
    internal class Rest
    {
        public static HttpClient Client { get; } = new HttpClient();

        #region JsonNode
        public static Task<JsonNode?> PutAsync(HttpRequestMessage request) => SendAsync(request, HttpMethod.Put);
        public static Task<JsonNode?> PostAsync(HttpRequestMessage request) => SendAsync(request, HttpMethod.Post);
        public static Task<JsonNode?> GetAsync(HttpRequestMessage request) => SendAsync(request, HttpMethod.Get);

        private static async Task<JsonNode?> SendAsync(HttpRequestMessage request, HttpMethod expectedMethod)
        {
            if (request.Method != expectedMethod)
                throw new ArgumentException($"Expected {expectedMethod} but got {request.Method}", nameof(request));

            using (request)
            {
                try
                {
                    Debug.WriteDebug($"{request.Method} {request.RequestUri}");
                    using var response = await Client.SendAsync(request);
                    var content = await response.Content.ReadAsStringAsync();
                    Debug.WriteDebug($"{(int)response.StatusCode} {response.StatusCode} {content}");
                    Console.WriteLine(response.StatusCode);
                    if (string.IsNullOrEmpty(content)) return null;
                    return JsonNode.Parse(content);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error");
                    InternalEx.WriteEx(ex);
                    return null;
                }
            }
        }
        #endregion
        #region T Class
        public static Task<T?> PutAsync<T>(HttpRequestMessage request) where T : class => SendAsync<T>(request, HttpMethod.Put);
        public static Task<T?> PostAsync<T>(HttpRequestMessage request) where T : class => SendAsync<T>(request, HttpMethod.Post);
        public static Task<T?> GetAsync<T>(HttpRequestMessage request) where T : class => SendAsync<T>(request, HttpMethod.Get);

        private static async Task<T?> SendAsync<T>(HttpRequestMessage request, HttpMethod expectedMethod) where T : class
        {
            if (request.Method != expectedMethod)
                throw new ArgumentException($"Expected {expectedMethod} but got {request.Method}", nameof(request));

            using (request)
            {
                try
                {
                    Debug.WriteDebug($"{request.Method} {request.RequestUri}");
                    using var response = await Client.SendAsync(request);
                    var content = await response.Content.ReadAsStringAsync();
                    Debug.WriteDebug($"{(int)response.StatusCode} {response.StatusCode} {content}");
                    Console.WriteLine(response.StatusCode);
                    if (string.IsNullOrEmpty(content)) return null;
                    return JsonSerializer.Deserialize<T>(content);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error");
                    InternalEx.WriteEx(ex);
                    return null;
                }
            }
        }
        #endregion
        #region StatusCode
        public static async Task<HttpStatusCode?> DeleteAsync(HttpRequestMessage request)
        {
            if (request.Method != HttpMethod.Delete)
                throw new ArgumentException($"Expected DELETE but got {request.Method}", nameof(request));

            using (request)
            {
                try
                {
                    using var response = await Client.SendAsync(request);
                    return response.StatusCode;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error");
                    InternalEx.WriteEx(ex);
                    return null;
                }
            }
        }
        #endregion
    }
}
