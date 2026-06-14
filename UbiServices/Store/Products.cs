using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace UbiServices.Store
{
    public partial class Products
    {
        /// <summary>
        /// Getting the Storefront data from productIds
        /// </summary>
        /// <param name="countrycode">Country Code</param>
        /// <param name="products">List of productIds</param>
        /// <param name="expands">List of expandable</param>
        /// <param name="IsPC">Ubisoft or UplayPC</param>
        /// <param name="prodversion">Prod(Shop) Version</param>
        /// <returns>JObject or Null</returns>
        public static async Task<JsonNode?> GetStoreFrontByProductsAsync(Enums.CountryCode countrycode, List<string> products, List<string> expands, bool IsPC = true, Enums.StoreVersion prodversion = Enums.StoreVersion.v22_10)
        {
            string store = "";
            if (IsPC)
            {
                store = "_uplaypc";
            }
            else
            {
                store = "_ubisoft";
            }
            string URL = $"https://store.ubi.com/s/{countrycode.ToString()}{store}/dw/shop/{prodversion.ToString()}/products/(";
            string URL_End = ")?client_id=2a3b13e8-a80b-4795-853a-4cd52645919b";

            if (products == null || products.Count == 0)
            {
                return null;
            }
            else if (products.Count == 1)
            {
                URL += products[0] + URL_End;
            }
            else
            {
                var productwithcommas = String.Join(",", products);
                URL += productwithcommas + URL_End;
            }

            if (expands == null || expands.Count == 0)
            {
                //Do nothing or debug print
            }
            else
            {
                var expandswithcommas = String.Join(",", expands);
                URL += "&expand=" + expandswithcommas;
            }

            //Console.WriteLine(URL);
            var request = new HttpRequestMessage(HttpMethod.Get, URL);

            return await Rest.GetAsync(request);
        }



        public static async Task<JsonNode?> GetUbisoftPlusAsync()
        {
            string URL = $"https://public-ubiservices.ubi.com/v1/applications/global/webservices/ubisoftplus/vault/products?storefront=ie";
            var request = new HttpRequestMessage(HttpMethod.Get, URL);

            return await Rest.GetAsync(request);
        }

        #region Deprecated Sync Wrappers
        /// <summary>See <see cref="GetStoreFrontByProductsAsync"/>.</summary>
        [Obsolete("Use GetStoreFrontByProductsAsync instead")]
        public static JsonNode? GetStoreFrontByProducts(Enums.CountryCode countrycode, List<string> products, List<string> expands, bool IsPC = true, Enums.StoreVersion prodversion = Enums.StoreVersion.v22_10)
            => GetStoreFrontByProductsAsync(countrycode, products, expands, IsPC, prodversion).GetAwaiter().GetResult();

        /// <summary>See <see cref="GetUbisoftPlusAsync"/>.</summary>
        [Obsolete("Use GetUbisoftPlusAsync instead")]
        public static JsonNode? GetUbisoftPlus()
            => GetUbisoftPlusAsync().GetAwaiter().GetResult();
        #endregion
    }
}
