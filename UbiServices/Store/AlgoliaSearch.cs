using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using UbiServices.Records;

namespace UbiServices.Store
{
    public static class AlgoliaSearch
    {
        /// <summary>
        /// Post Request datas to get the Search result<br/>
        /// IndexNames: (storetype)_product_suggestion,(storetype)_best_sellers_query_suggestions
        /// </summary>
        /// <param name="requests"></param>
        /// <returns>JObject or Null</returns>
        public static async Task<JsonNode?> PostStoreAlgoliaSearchAsync(List<Request> requests)
        {
            string URL = $"https://xely3u4lod-dsn.algolia.net/1/indexes/*/queries?x-algolia-agent=Algolia%20for%20JavaScript%20(3.35.1)%3B%20Browser&x-algolia-application-id=XELY3U4LOD&x-algolia-api-key=5638539fd9edb8f2c6b024b49ec375bd";
            var request = new HttpRequestMessage(HttpMethod.Post, URL);

            var req = new RequestRoot(requests);
            request.Content = new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json");

            return await Rest.PostAsync(request);
        }

        /// <summary>
        /// Query in Ubisoft Algolia Database via items
        /// </summary>
        /// <param name="storeType">ie,uk,us</param>
        /// <param name="productIds">List of productIds</param>
        /// <returns>JObject or Null</returns>
        public static async Task<JsonNode?> PostStoreAlgoliaQueryAsync(Enums.CountryCode storeType, List<string> productIds)
        {
            string URL = $"https://xely3u4lod-dsn.algolia.net/1/indexes/{storeType.ToString()}_custom_MFE/query?x-algolia-agent=Algolia%20for%20JavaScript%20(4.8.5)%3B%20Browser&x-algolia-application-id=XELY3U4LOD&x-algolia-api-key=5638539fd9edb8f2c6b024b49ec375bd";
            var request = new HttpRequestMessage(HttpMethod.Post, URL);
            string jointed = "";
            if (productIds.Count == 1)
            {
                jointed = productIds[0];
            }
            else
            {
                jointed = string.Join(",", productIds);
            }

            request.Content = new StringContent("{\"query\":\"" + jointed + "\"}", Encoding.UTF8, "application/json");

            return await Rest.PostAsync(request);
        }

        public static async Task<JsonNode?> GetStoreAlgoliaAsync(Enums.LocaleCode locale)
        {
            string URL = $"https://avcvysejs1-dsn.algolia.net/1/indexes/products_{locale.ToString()}_default?&query=&hitsPerPage=10000";
            var request = new HttpRequestMessage(HttpMethod.Get, URL);
            request.Headers.TryAddWithoutValidation("X-Algolia-Api-Key", "9258b782262f815cdfee54a00cf69d02");
            request.Headers.TryAddWithoutValidation("X-Algolia-Application-Id", "AVCVYSEJS1");

            return await Rest.GetAsync(request);
        }

        #region Deprecated Sync Wrappers
        /// <summary>See <see cref="PostStoreAlgoliaSearchAsync"/>.</summary>
        [Obsolete("Use PostStoreAlgoliaSearchAsync instead")]
        public static JsonNode? PostStoreAlgoliaSearch(List<Request> requests)
            => PostStoreAlgoliaSearchAsync(requests).GetAwaiter().GetResult();

        /// <summary>See <see cref="PostStoreAlgoliaQueryAsync"/>.</summary>
        [Obsolete("Use PostStoreAlgoliaQueryAsync instead")]
        public static JsonNode? PostStoreAlgoliaQuery(Enums.CountryCode storeType, List<string> productIds)
            => PostStoreAlgoliaQueryAsync(storeType, productIds).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetStoreAlgoliaAsync"/>.</summary>
        [Obsolete("Use GetStoreAlgoliaAsync instead")]
        public static JsonNode? GetStoreAlgolia(Enums.LocaleCode locale)
            => GetStoreAlgoliaAsync(locale).GetAwaiter().GetResult();
        #endregion
    }
}
