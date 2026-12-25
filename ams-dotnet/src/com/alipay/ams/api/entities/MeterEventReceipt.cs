using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class MeterEventReceipt
    {

        public MeterEventReceipt() { }

        

        public MeterEventReceipt( string meterId , string eventName , string customerId , string idempotencyKey , long? eventTimestamp)
        {
            this.MeterId = meterId;
            this.EventName = eventName;
            this.CustomerId = customerId;
            this.IdempotencyKey = idempotencyKey;
            this.EventTimestamp = eventTimestamp;
        }

            public string MeterId { get; set; }
            public string EventName { get; set; }
            public string CustomerId { get; set; }
            public string IdempotencyKey { get; set; }
            public long? EventTimestamp { get; set; }

        

    }

}
