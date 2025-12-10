using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TataLoginRequest
    {
        public string email { get; set; }
        public string password { get; set; }
    }
    public class TataLoginResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("number_of_days_left")]
        public int NumberOfDaysLeft { get; set; }

        public bool Success { get; set; }
    }
}
