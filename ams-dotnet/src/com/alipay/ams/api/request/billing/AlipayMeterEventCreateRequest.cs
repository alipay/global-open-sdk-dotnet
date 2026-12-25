using com.alipay.ams.api.response.billing;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.billing
{

public class AlipayMeterEventCreateRequest : AMSRequest<AlipayMeterEventCreateResponse>
    {

        public AlipayMeterEventCreateRequest() { }

        

        public AlipayMeterEventCreateRequest( string eventName , string usageScenario , string idempotencyKey , long? eventTimestamp , Dictionary<string, string> payload)
        {
            this.EventName = eventName;
            this.UsageScenario = usageScenario;
            this.IdempotencyKey = idempotencyKey;
            this.EventTimestamp = eventTimestamp;
            this.Payload = payload;
        }

            public string EventName { get; set; }
            public string UsageScenario { get; set; }
            public string IdempotencyKey { get; set; }
            public long? EventTimestamp { get; set; }
            public Dictionary<string, string> Payload { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/meter/event/create"; } 


    }

}
