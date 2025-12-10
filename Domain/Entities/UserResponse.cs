using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Agent
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Status { get; set; }
        public string FollowMeNumber { get; set; }
    }

    public class UserRole
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class UserResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LoginId { get; set; }
        public bool IsLoginBasedCallingEnabled { get; set; }
        public bool IsInternationalOutboundEnabled { get; set; }
        public UserRole UserRole { get; set; }
        public string Extension { get; set; }
        public int UserStatus { get; set; }
        public string Intercom { get; set; }
        public Agent Agent { get; set; }
    }

    public class UserListResponse
    {
        public bool HasMore { get; set; }
        public int Count { get; set; }
        public int LastSeenId { get; set; }
        public List<UserResponse> Data { get; set; }
    }
}
