using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace UbiServices
{
    internal class Rest
    {
        public static HttpClient Client { get; } = new HttpClient();

        #region JsonNode
        public static JsonNode? Put(HttpRequestMessage request) => Send(request, HttpMethod.Put);
        public static JsonNode? Post(HttpRequestMessage request) => Send(request, HttpMethod.Post);
        public static JsonNode? Get(HttpRequestMessage request) => Send(request, HttpMethod.Get);

        private static JsonNode? Send(HttpRequestMessage request, HttpMethod expectedMethod)
        {
            if (request.Method != expectedMethod)
                throw new ArgumentException($"Expected {expectedMethod} but got {request.Method}", nameof(request));

            using (request)
            {
                try
                {
                    Debug.WriteDebug($"{request.Method} {request.RequestUri}");
                    using var response = Client.SendAsync(request).Result;
                    var content = response.Content.ReadAsStringAsync().Result;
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
        public static T? Put<T>(HttpRequestMessage request) where T : class => Send<T>(request, HttpMethod.Put);
        public static T? Post<T>(HttpRequestMessage request) where T : class => Send<T>(request, HttpMethod.Post);
        public static T? Get<T>(HttpRequestMessage request) where T : class => Send<T>(request, HttpMethod.Get);

        private static T? Send<T>(HttpRequestMessage request, HttpMethod expectedMethod) where T : class
        {
            if (request.Method != expectedMethod)
                throw new ArgumentException($"Expected {expectedMethod} but got {request.Method}", nameof(request));

            using (request)
            {
                try
                {
                    Debug.WriteDebug($"{request.Method} {request.RequestUri}");
                    using var response = Client.SendAsync(request).Result;
                    var content = response.Content.ReadAsStringAsync().Result;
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
        public static HttpStatusCode? Delete(HttpRequestMessage request)
        {
            if (request.Method != HttpMethod.Delete)
                throw new ArgumentException($"Expected DELETE but got {request.Method}", nameof(request));

            using (request)
            {
                try
                {
                    using var response = Client.SendAsync(request).Result;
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
