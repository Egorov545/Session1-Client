using Newtonsoft.Json;
using System.Net.Http;
using System.Text;


namespace Session1_Client
{
    public class APIMethod
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private static readonly string _apiBaseUrl = "http://localhost:5181";

        public static T Get<T>(string endpoint)
        {            
            var response = _httpClient.GetAsync(_apiBaseUrl + endpoint).Result;            
            if (!response.IsSuccessStatusCode)
            {
                return default(T);
            }
            
            var content = response.Content.ReadAsStringAsync().Result;            
            var data = JsonConvert.DeserializeObject<T>(content);
            return data;
        }
        public static string Post<T>(T body, string endpoint)
        {            
            var json = JsonConvert.SerializeObject(body);            
            var content = new StringContent(json, Encoding.UTF8, "application/json");            
            var result = _httpClient.PostAsync(_apiBaseUrl + endpoint, content).Result;            
            if (!result.IsSuccessStatusCode)
            {
                throw new HttpRequestException(result.ReasonPhrase);
            }
           
            return result.ToString();
        }
        public static string Put<T>(T body, int id, string endpoint)
        {
            var json = JsonConvert.SerializeObject(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var result = _httpClient.PutAsync(_apiBaseUrl + endpoint + "/" + id.ToString(), content).Result;
            if (!result.IsSuccessStatusCode)
            {
                throw new HttpRequestException(result.ReasonPhrase);
            }
            return result.ToString();
        }
        public static string Delete(int id, string endpoint)
        {
            var res = _httpClient.DeleteAsync(_apiBaseUrl + endpoint + "/" + id.ToString()).Result;
            return res.ToString();
        }
    }
}
