using Domain.Data;
using Domain.Entities;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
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
        private readonly EchoCacheDbContext _context;
        // Constructor with HttpClient injected and base address set
        public TataAuthService(HttpClient httpClient, IConfiguration configuration,EchoCacheDbContext context)
        {
            // Set the BaseAddress for the HTTP Client
            _httpClient = httpClient;
            _configuration = configuration;
            _context = context;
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
        public async Task<List<CallRecord>> GetCallRecordsAsync()
        {
            await EnsureTokenAsync();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _bearerToken);

            var allRecords = new List<CallRecord>();

            int currentPage = 1;
            int totalPages = 1; // will be recalculated after first call

            do
            {
                var response = await _httpClient.GetAsync($"/v1/call/records?page={currentPage}");
                response.EnsureSuccessStatusCode();

                var responseJson = await response.Content.ReadAsStringAsync();

                var data = JsonSerializer.Deserialize<CallRecordsResponse>(
                    responseJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (data?.Results != null && data.Results.Any())
                {
                    // Save page-wise records
                    await SaveCallRecordsAsync(data.Results);

                    allRecords.AddRange(data.Results);
                }

                // Calculate total pages only once (safe)
                totalPages = (int)Math.Ceiling((double)data.Count / data.Size);

                currentPage++;

            } while (currentPage <= totalPages);

            return allRecords;
        }

        //public async Task<CallRecordsResponse> GetCallRecordsAsync()
        //{
        //    await EnsureTokenAsync();

        //    _httpClient.DefaultRequestHeaders.Authorization =
        //        new AuthenticationHeaderValue("Bearer", _bearerToken);

        //    var response = await _httpClient.GetAsync("/v1/call/records");
        //    response.EnsureSuccessStatusCode();

        //    var responseJson = await response.Content.ReadAsStringAsync();

        //    var data = JsonSerializer.Deserialize<CallRecordsResponse>(responseJson,new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        //    if (data?.Results != null)
        //        await SaveCallRecordsAsync(data.Results);

        //    return data;
        //}
        //Save Call Record to DB
        public async Task SaveCallRecordsAsync(List<CallRecord> records)
        {
            if (records == null || !records.Any())
                return;

            // 1. Collect all IDs from API response
            var incomingIds = records.Select(r => r.Id).ToList();

            // 2. Fetch existing IDs in one DB call
            var existingIds = await _context.CallRecordInfo
                .Where(x => incomingIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToListAsync();

            // 3. Filter only NEW records (not in DB yet)
            var newRecords = records
                .Where(r => !existingIds.Contains(r.Id))
                .ToList();

            if (!newRecords.Any())
                return; // nothing to insert

            // 4. Convert DTO → DB Entity
            var entities = newRecords.Select(r => new CallRecordsInformation
            {
                Id = r.Id,
                CallId = r.Call_Id,
                Uuid = r.Uuid,
                Direction = r.Direction,
                Description = r.Description,
                DetailedDescription = r.Detailed_Description,
                Status = r.Status,
                RecordingUrl = r.Recording_Url,
                Service = r.Service,
                Date = r.Date,
                Time = r.Time,
                EndStamp = r.End_Stamp,
                CallDuration = r.Call_Duration,
                AnsweredSeconds = r.Answered_Seconds,
                AgentNumber = r.Agent_Number,
                AgentName = r.Agent_Name,
                ClientNumber = r.Client_Number,
                DidNumber = r.Did_Number,
                Reason = r.Reason,
                HangupCause = r.Hangup_Cause,
                ContactId = r.Contact_Details?.Id,
                ContactField0 = r.Contact_Details?.Field_0,
                ContactField1 = r.Contact_Details?.Field_1
            })
            .ToList();
            var findEmptyURL = entities.Where(n => n.RecordingUrl == null).ToList();
            entities = entities.Where(e => e.RecordingUrl != null).ToList();
            // 5. Add new records in bulk
            _context.CallRecordInfo.AddRange(entities);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                var inner = ex.InnerException?.Message;
                throw new Exception(inner, ex);
            }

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
