using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class Event
    {

        public Event() { }

        

        public Event( string idempotencyKey , long? eventTimestamp , EventPayload payload)
        {
            this.IdempotencyKey = idempotencyKey;
            this.EventTimestamp = eventTimestamp;
            this.Payload = payload;
        }

            public string IdempotencyKey { get; set; }
            public long? EventTimestamp { get; set; }
            public EventPayload Payload { get; set; }
            /// <summary>Send SUBSCRIPTION for every event.</summary>
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string UsageScenario { get; set; }

        

    }

}
