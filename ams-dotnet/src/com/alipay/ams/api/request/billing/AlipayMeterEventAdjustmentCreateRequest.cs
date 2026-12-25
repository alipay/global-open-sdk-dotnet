using com.alipay.ams.api.response.billing;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.billing
{

public class AlipayMeterEventAdjustmentCreateRequest : AMSRequest<AlipayMeterEventAdjustmentCreateResponse>
    {

        public AlipayMeterEventAdjustmentCreateRequest() { }

        

        public AlipayMeterEventAdjustmentCreateRequest( string requestId , string eventName , string customerId , string type , MeterEventCancel cancel)
        {
            this.RequestId = requestId;
            this.EventName = eventName;
            this.CustomerId = customerId;
            this.Type = type;
            this.Cancel = cancel;
        }

            public string RequestId { get; set; }
            public string EventName { get; set; }
            public string CustomerId { get; set; }
            public string Type { get; set; }
            public MeterEventCancel Cancel { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/meter/eventAdjustment/create"; } 


    }

}
