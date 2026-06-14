using System;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using RestSharp;

namespace UbiServices
{
    internal class Rest
    {
        #region JsonNode
        public static JsonNode? Put(RestClient client, RestRequest request)
        {
            try
            {
                Debug.WriteDebug(JsonSerializer.Serialize(request));
                RestResponse response = client.PutAsync(request).Result;
                Debug.WriteDebug(JsonSerializer.Serialize(response));
                if (response.Content != null)
                {
                    Console.WriteLine(response.StatusCode);
                    return JsonNode.Parse(response.Content);
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error");
                InternalEx.WriteEx(ex);
                return null;
            }
        }

        public static JsonNode? Post(RestClient client, RestRequest request)
        {
            try
            {
                Debug.WriteDebug(JsonSerializer.Serialize(request));
                RestResponse response = client.PostAsync(request).Result;
                Debug.WriteDebug(JsonSerializer.Serialize(response));
                if (response.Content != null)
                {
                    Console.WriteLine(response.StatusCode);
                    return JsonNode.Parse(response.Content);
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error");
                InternalEx.WriteEx(ex);
                return null;
            }
        }

        public static JsonNode? Get(RestClient client, RestRequest request)
        {
            try
            {
                Debug.WriteDebug(JsonSerializer.Serialize(request));
                RestResponse response = client.GetAsync(request).Result;
                Debug.WriteDebug(JsonSerializer.Serialize(response));
                if (response.Content != null)
                {
                    Console.WriteLine(response.StatusCode);
                    return JsonNode.Parse(response.Content);
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error");
                InternalEx.WriteEx(ex);
                return null;
            }
        }
        #endregion
        #region T Class
        public static T? Put<T>(RestClient client, RestRequest request) where T : class
        {
            try
            {
                Debug.WriteDebug(JsonSerializer.Serialize(request));
                RestResponse response = client.PutAsync(request).Result;
                Debug.WriteDebug(JsonSerializer.Serialize(response));
                if (response.Content != null)
                {
                    Console.WriteLine(response.StatusCode);
                    return JsonSerializer.Deserialize<T>(response.Content);
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error");
                InternalEx.WriteEx(ex);
                return null;
            }
        }

        public static T? Post<T>(RestClient client, RestRequest request) where T : class
        {
            try
            {
                Debug.WriteDebug(JsonSerializer.Serialize(request));
                RestResponse response = client.PostAsync(request).Result;
                Debug.WriteDebug(JsonSerializer.Serialize(response));
                if (response.Content != null)
                {
                    Console.WriteLine(response.StatusCode);
                    return JsonSerializer.Deserialize<T>(response.Content);
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error");
                InternalEx.WriteEx(ex);
                return null;
            }
        }

        public static T? Get<T>(RestClient client, RestRequest request) where T : class
        {
            try
            {
                Debug.WriteDebug(JsonSerializer.Serialize(request));
                RestResponse response = client.GetAsync(request).Result;
                Debug.WriteDebug(JsonSerializer.Serialize(response));
                if (response.Content != null)
                {
                    Console.WriteLine(response.StatusCode);
                    return JsonSerializer.Deserialize<T>(response.Content);
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error");
                InternalEx.WriteEx(ex);
                return null;
            }
        }
        #endregion
        #region StatusCode
        public static HttpStatusCode? Delete(RestClient client, RestRequest request)
        {
            try
            {
                RestResponse response = client.DeleteAsync(request).Result;
                return response.StatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error");
                InternalEx.WriteEx(ex);
                return null;
            }
        }
        #endregion
    }
}
