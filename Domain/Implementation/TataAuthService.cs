using Domain.Entities;
using Domain.Interface;
using Microsoft.Extensions.Configuration;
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
        private string _bearerToken;
        private DateTime _tokenExpiryTime;
        private readonly IConfiguration _configuration;
        // Constructor with HttpClient injected and base address set
        public TataAuthService(HttpClient httpClient, IConfiguration configuration)
        {
            // Set the BaseAddress for the HTTP Client
            _httpClient = httpClient;
            _configuration = configuration;
            _httpClient.BaseAddress = new Uri(_configuration["TataSmartFlo:BaseUrl"]);
            //_httpClient.BaseAddress = new Uri("https://api-smartflo.tatateleservices.com");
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
        public async Task<string> GenerateTokenAsync()
        {   
            var email = _configuration["TataSmartFlo:Email"];
            var password = _configuration["TataSmartFlo:Password"];

            var loginRequest = new TataLoginRequest
            {
                email = email,
                password = password
            };

            var json = JsonSerializer.Serialize(loginRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/v1/auth/login", content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            var loginResponse = JsonSerializer.Deserialize<TataLoginResponse>(responseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            // Store the token and expiry time
            _bearerToken = loginResponse?.AccessToken;
            _tokenExpiryTime = DateTime.UtcNow.AddSeconds(loginResponse?.ExpiresIn ?? 0);

            return _bearerToken;
        }
        private bool IsTokenExpired()
        {
            return DateTime.UtcNow >= _tokenExpiryTime;
        }
        private async Task EnsureTokenAsync()
        {
            if (string.IsNullOrEmpty(_bearerToken) || IsTokenExpired())
                await GenerateTokenAsync();
        }
        // Get the list of users
        public async Task<UserListResponse> GetUsersAsync()
        {
            // Ensure we have a valid token
            await EnsureTokenAsync();

            // Set Authorization header with Bearer token
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _bearerToken);

            var response = await _httpClient.GetAsync("/v1/users");
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<UserListResponse>(responseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // Get a single user by ID
        public async Task<UserResponse> GetUserByIdAsync(string userId)
        {
            // Ensure we have a valid token
            await EnsureTokenAsync();

            // Set Authorization header with Bearer token
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _bearerToken);

            var response = await _httpClient.GetAsync($"/v1/user/{userId}");
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<UserResponse>(responseJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        // Get Auto Attendant List - IVR
        public async Task<List<AutoAttendantResponse>> GetAutoAttendantsAsync()
        {
            await EnsureTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _bearerToken);

            var response = await _httpClient.GetAsync("/v1/auto_attendants");
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<AutoAttendantResponse>>(responseJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        //Get Auto Attendant By Id -IVR
        public async Task<AutoAttendantResponse> GetAutoAttendantByIdAsync(string id)
        {
            await EnsureTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _bearerToken);

            var response = await _httpClient.GetAsync($"/v1/auto_attendant/{id}");
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<AutoAttendantResponse>(responseJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        //Get Call Records
        public async Task<CallRecordsResponse> GetCallRecordsAsync()
        {
            await EnsureTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _bearerToken);

            var response = await _httpClient.GetAsync("/v1/call/records");
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<CallRecordsResponse>(responseJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        // Get System Recordings
        public async Task<List<SystemRecordingResponse>> GetSystemRecordingsAsync()
        {
            await EnsureTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _bearerToken);

            var response = await _httpClient.GetAsync("/v1/recordings");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<SystemRecordingResponse>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        // Get Live Call
        public async Task<List<LiveCall>> GetLiveCallsAsync()
        {
            await EnsureTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _bearerToken);

            var response = await _httpClient.GetAsync("/v1/live_calls");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<LiveCall>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        //Get Call Notes
        public async Task<CallNotesResponse> GetCallNotesAsync(string clientNumber)
        {
            await EnsureTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _bearerToken);

            var response = await _httpClient.GetAsync($"/v1/call/notes/{clientNumber}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<CallNotesResponse>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }


    }

}
