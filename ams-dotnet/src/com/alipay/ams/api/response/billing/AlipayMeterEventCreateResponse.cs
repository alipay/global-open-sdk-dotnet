using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.billing
{

public class AlipayMeterEventCreateResponse : AMSResponse
    {

        public AlipayMeterEventCreateResponse() { }

        

        public AlipayMeterEventCreateResponse( Result result , MeterEventReceipt meterEvent , long? retryAfter)
        {
            this.Result = result;
            this.MeterEvent = meterEvent;
            this.RetryAfter = retryAfter;
        }

            public Result Result { get; set; }
            public MeterEventReceipt MeterEvent { get; set; }
            public long? RetryAfter { get; set; }

        

    }

}
