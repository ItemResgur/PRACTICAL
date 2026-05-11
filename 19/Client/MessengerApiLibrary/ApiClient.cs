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

    public class UserCredentials
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class TokenResponse
    {
        public string Token { get; set; } = string.Empty;
    }

    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public ApiClient(string baseUrl = "http://localhost:5234/api")
        {
            _httpClient = new HttpClient();
            _baseUrl = baseUrl;
        }

        public async Task<(bool Success, string Message)> RegisterAsync(string username, string password)
        {
            var creds = new UserCredentials { Username = username, Password = password };
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/auth/register", creds);
            
            if (response.IsSuccessStatusCode) return (true, "Успешно");
            var error = await response.Content.ReadAsStringAsync();
            return (false, error);
        }

        public async Task<(bool Success, string Token, string Error)> LoginAsync(string username, string password)
        {
            var creds = new UserCredentials { Username = username, Password = password };
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/auth/login", creds);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<TokenResponse>();
                if (result != null)
                {
                    return (true, result.Token, string.Empty);
                }
            }
            
            var error = await response.Content.ReadAsStringAsync();
            return (false, string.Empty, error);
        }

        public async Task<List<Message>?> GetMessagesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Message>>($"{_baseUrl}/messages");
        }

        public async Task<bool> SendMessageAsync(string token, string messageText)
        {
            var payload = new 
            {
                Message = messageText,
                Token = token
            };

            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/messages", payload);
            return response.IsSuccessStatusCode;
        }
    }
}