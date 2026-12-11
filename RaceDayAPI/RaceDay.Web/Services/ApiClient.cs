using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using RaceDay.Web.Models;

namespace RaceDay.Web.Services
{
    //This service class is to handle all the communication with the API
    public class ApiClient
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApiClient(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        private HttpRequestMessage CreateRequest(HttpMethod method, string endpoint)
        {
            return new HttpRequestMessage(method, endpoint);
        }

        //This is to fetch data from an API endpoint
        public async Task<T?> GetAsync<T>(string endpoint)
        {
            var client = _httpClientFactory.CreateClient("RaceDayApi");
            var request = CreateRequest(HttpMethod.Get, endpoint);
            var response = await client.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<T>();
            }

            return default;
        }

        //This is to send new data to an API endpoint (JSON)
        public async Task<HttpResponseMessage> PostAsync<T>(string endpoint, T data)
        {
            var client = _httpClientFactory.CreateClient("RaceDayApi");
            var request = CreateRequest(HttpMethod.Post, endpoint);
            request.Content = JsonContent.Create(data);

            return await client.SendAsync(request);
        }

        public async Task<HttpResponseMessage> PostMultipartAsync(string endpoint, EventModel model)
        {
            var client = _httpClientFactory.CreateClient("RaceDayApi");
            var request = CreateRequest(HttpMethod.Post, endpoint);

            var content = new MultipartFormDataContent();
            content.Add(new StringContent(model.Name ?? string.Empty), "Name");
            content.Add(new StringContent(model.Description ?? string.Empty), "Description");
            content.Add(new StringContent(model.EventDate.ToString("yyyy-MM-ddTHH:mm:ss")), "EventDate");
            content.Add(new StringContent(model.Location ?? string.Empty), "Location");
            content.Add(new StringContent(model.EventType ?? string.Empty), "EventType");
            content.Add(new StringContent(model.Distance.ToString()), "Distance");
            content.Add(new StringContent("Upcoming"), "Status");

            if (model.BannerImage != null && model.BannerImage.Length > 0)
            {
                var fileStreamContent = new StreamContent(model.BannerImage.OpenReadStream());
                content.Add(fileStreamContent, "BannerImage", model.BannerImage.FileName);
            }

            request.Content = content;
            return await client.SendAsync(request);
        }

        //This is to update existing data at an API endpoint (JSON)
        public async Task<HttpResponseMessage> PutAsync<T>(string endpoint, T data)
        {
            var client = _httpClientFactory.CreateClient("RaceDayApi");
            var request = CreateRequest(HttpMethod.Put, endpoint);
            request.Content = JsonContent.Create(data);

            return await client.SendAsync(request);
        }

        public async Task<HttpResponseMessage> PutMultipartAsync(string endpoint, EventModel model)
        {
            var client = _httpClientFactory.CreateClient("RaceDayApi");
            var request = CreateRequest(HttpMethod.Put, endpoint);

            var content = new MultipartFormDataContent();
            content.Add(new StringContent(model.Name ?? string.Empty), "Name");
            content.Add(new StringContent(model.Description ?? string.Empty), "Description");
            content.Add(new StringContent(model.EventDate.ToString("yyyy-MM-ddTHH:mm:ss")), "EventDate");
            content.Add(new StringContent(model.Location ?? string.Empty), "Location");
            content.Add(new StringContent(model.EventType ?? string.Empty), "EventType");
            content.Add(new StringContent(model.Distance.ToString()), "Distance");
            content.Add(new StringContent("Upcoming"), "Status");

            if (model.BannerImage != null && model.BannerImage.Length > 0)
            {
                var fileStreamContent = new StreamContent(model.BannerImage.OpenReadStream());
                content.Add(fileStreamContent, "BannerImage", model.BannerImage.FileName);
            }

            request.Content = content;
            return await client.SendAsync(request);
        }

        //This is to remove a resource through an API endpoint
        public async Task<HttpResponseMessage> DeleteAsync(string endpoint)
        {
            var client = _httpClientFactory.CreateClient("RaceDayApi");
            var request = CreateRequest(HttpMethod.Delete, endpoint);
            return await client.SendAsync(request);
        }
    }
}
//Reference List:

//Microsoft (2026) HttpClient Class (System.Net.Http). Microsoft Learn.
//[Online].Available at: https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient?view=net-10.0 
//[Accessed: 09 November 2026]

//OpenAI (2023) ChatGPT (Mar 14 version) [Large language model]. [Online].Available at: https://chat.openai.com/chat 
//[Accessed: 09 November 2026]

