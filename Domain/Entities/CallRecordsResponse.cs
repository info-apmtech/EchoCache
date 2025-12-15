using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class CallRecordsResponse
    {
        public int Count { get; set; }
        public int Limit { get; set; }
        public int Size { get; set; }
        public int Page { get; set; }
        public List<CallRecord> Results { get; set; }
    }

    public class CallRecord
    {
        public string Id { get; set; }
        public string Call_Id { get; set; }
        public string Uuid { get; set; }
        public string Direction { get; set; }
        public string Description { get; set; }
        public string Detailed_Description { get; set; }
        public string Status { get; set; }
        public string Recording_Url { get; set; }
        public string Service { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string End_Stamp { get; set; }
        public double? Call_Duration { get; set; }
        public double? Answered_Seconds { get; set; }
        public string Agent_Number { get; set; }
        public string Agent_Name { get; set; }
        public string Client_Number { get; set; }
        public string Did_Number { get; set; }
        public string Reason { get; set; }
        public string Hangup_Cause { get; set; }
        public ContactDetails Contact_Details { get; set; }
        public List<CallFlow> Call_Flow { get; set; }
    }

    public class ContactDetails
    {
        public long Id { get; set; }
        public string Field_0 { get; set; }
        public string Field_1 { get; set; }
    }

    public class CallFlow
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string Id { get; set; }
        public string Value { get; set; }
        public JsonElement Time { get; set; }
        public string ReadableTime { get; set; }
        public DateTime? ParsedTime
        {
            get
            {
                try
                {
                    if (Time.ValueKind == JsonValueKind.String)
                        return DateTime.Parse(Time.GetString());

                    if (Time.ValueKind == JsonValueKind.Object &&
                        Time.TryGetProperty("$numberLong", out var longNode))
                    {
                        var ms = long.Parse(longNode.GetString());
                        return DateTimeOffset.FromUnixTimeMilliseconds(ms).DateTime;
                    }
                }
                catch { }
                return null;
            }
        }
    }
    public class LiveCall
    {
        public int Id { get; set; }

        [JsonPropertyName("user_id")]
        public int UserId { get; set; }

        [JsonPropertyName("client_id")]
        public int? ClientId { get; set; }

        [JsonPropertyName("call_id")]
        public string CallId { get; set; }

        public int Direction { get; set; }
        public string Source { get; set; }
        public string Type { get; set; }
        public string Did { get; set; }

        [JsonPropertyName("multiple_destination_type")]
        public string MultipleDestinationType { get; set; }

        [JsonPropertyName("multiple_destination_name")]
        public string MultipleDestinationName { get; set; }

        public string Destination { get; set; }
        public string State { get; set; }

        [JsonPropertyName("queue_state")]
        public string QueueState { get; set; }

        [JsonPropertyName("channel_id")]
        public string ChannelId { get; set; }

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }

        [JsonPropertyName("sip_domain")]
        public string SipDomain { get; set; }

        [JsonPropertyName("broadcast_id")]
        public string BroadcastId { get; set; }

        [JsonPropertyName("broadcast_no")]
        public string BroadcastNo { get; set; }

        [JsonPropertyName("call_time")]
        public string CallTime { get; set; }

        [JsonPropertyName("agent_name")]
        public string AgentName { get; set; }

        [JsonPropertyName("customer_number")]
        public string CustomerNumber { get; set; }
    }
}
