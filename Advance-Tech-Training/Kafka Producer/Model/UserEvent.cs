using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kafka_Producer.Model
{
    public class UserEvent
    {
        public string UserId { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public string Page { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}
