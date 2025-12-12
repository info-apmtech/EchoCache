using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class AutoAttendantResponse
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Recording Recording { get; set; }
        public Destination Destination { get; set; }
        public string Created_At { get; set; }
        public string Updated_At { get; set; }
    }

    public class Recording
    {
        public string Id { get; set; }
        public string Type { get; set; }
    }

    public class Destination
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
    }

}
