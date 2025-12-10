using Domain.Entities;
using Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Domain.Implementation
{
    public class TataAuthService : ITataAuthService
    {
        private readonly HttpClient _httpClient;

        // Constructor with HttpClient injected and base address set
        public TataAuthService(HttpClient httpClient)
        {
            // Set the BaseAddress for the HTTP Client
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://api-smartflo.tatateleservices.com");
        }

        public async Task<TataLoginResponse> LoginAsync(TataLoginRequest request)
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/v1/auth/login", content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"API Response: {responseJson}");
            return JsonSerializer.Deserialize<TataLoginResponse>(responseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

    }

}
