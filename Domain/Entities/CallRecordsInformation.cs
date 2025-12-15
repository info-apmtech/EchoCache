using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class CallRecordsInformation
    {
        public string Id { get; set; }
        public string CallId { get; set; }
        public string Uuid { get; set; }
        public string Direction { get; set; }
        public string Description { get; set; }
        public string? DetailedDescription { get; set; }
        public string Status { get; set; }
        public string RecordingUrl { get; set; }
        public string Service { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string EndStamp { get; set; }
        public double? CallDuration { get; set; }
        public double? AnsweredSeconds { get; set; }
        public string? AgentNumber { get; set; }
        public string? AgentName { get; set; }
        public string ClientNumber { get; set; }
        public string DidNumber { get; set; }
        public string Reason { get; set; }
        public string HangupCause { get; set; }
        public long? ContactId { get; set; }
        public string? ContactField0 { get; set; }
        public string? ContactField1 { get; set; }
    }
}
