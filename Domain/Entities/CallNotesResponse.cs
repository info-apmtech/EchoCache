using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class CallNotesResponse
    {
        public int Count { get; set; }
        public int Limit { get; set; }
        public int Page { get; set; }
        public List<CallNoteRecord> Results { get; set; }
    }

    public class CallNoteRecord
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; }

        public CallDate Calldate { get; set; }

        [JsonPropertyName("call_hint")]
        public string CallHint { get; set; }

        public Notes Notes { get; set; }

        public string ReadableTime { get; set; }
        public string Date { get; set; }
    }

    public class CallDate
    {
        [JsonPropertyName("$date")]
        public CallDateValue Date { get; set; }
    }

    public class CallDateValue
    {
        [JsonPropertyName("$numberLong")]
        public string NumberLong { get; set; }
    }

    public class Notes
    {
        public string Message { get; set; }

        [JsonPropertyName("created_by")]
        public string CreatedBy { get; set; }

        public string Name { get; set; }
    }
}
