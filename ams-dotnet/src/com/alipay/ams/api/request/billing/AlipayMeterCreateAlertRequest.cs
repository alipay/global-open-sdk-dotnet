using com.alipay.ams.api.response.billing;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.billing
{

public class AlipayMeterCreateAlertRequest : AMSRequest<AlipayMeterCreateAlertResponse>
    {

        public AlipayMeterCreateAlertRequest() { }

        

        public AlipayMeterCreateAlertRequest( string alertRequestId , string alertName , string meterId , long? threshold , string recurrence , string customerScope , string customerId)
        {
            this.AlertRequestId = alertRequestId;
            this.AlertName = alertName;
            this.MeterId = meterId;
            this.Threshold = threshold;
            this.Recurrence = recurrence;
            this.CustomerScope = customerScope;
            this.CustomerId = customerId;
        }

            public string AlertRequestId { get; set; }
            public string AlertName { get; set; }
            public string MeterId { get; set; }
            public long? Threshold { get; set; }
            public string Recurrence { get; set; }
            public string CustomerScope { get; set; }
            public string CustomerId { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/meter/createAlert"; } 


    }

}
