using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace MessengerApiLibrary
{
    public class Message
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }

    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl;

        public ApiClient(string apiUrl = "http://localhost:5234/api/messages")
        {
            _httpClient = new HttpClient();
            _apiUrl = apiUrl;
        }

        public async Task<List<Message>?> GetMessagesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Message>>(_apiUrl);
        }

        public async Task<bool> SendMessageAsync(string username, string text)
        {
            var msg = new Message
            {
                Username = username,
                Text = text
            };

            var response = await _httpClient.PostAsJsonAsync(_apiUrl, msg);
            return response.IsSuccessStatusCode;
        }
    }
}