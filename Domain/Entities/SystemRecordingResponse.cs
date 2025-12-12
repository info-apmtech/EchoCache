using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class SystemRecordingResponse
    {
        public string Id { get; set; }
        public string Name { get; set; }

        [JsonPropertyName("music_on_hold")]
        public bool MusicOnHold { get; set; }

        public string Url { get; set; }

        [JsonPropertyName("default")]
        public bool IsDefault { get; set; }
    }

}
