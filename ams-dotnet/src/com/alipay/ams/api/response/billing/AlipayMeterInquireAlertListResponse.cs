using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.billing
{

public class AlipayMeterInquireAlertListResponse : AMSResponse
    {

        public AlipayMeterInquireAlertListResponse() { }

        

        public AlipayMeterInquireAlertListResponse( Result result , List<MeterAlert> alerts , MeterAlertPaginator paginator)
        {
            this.Result = result;
            this.Alerts = alerts;
            this.Paginator = paginator;
        }

            public Result Result { get; set; }
            public List<MeterAlert> Alerts { get; set; }
            public MeterAlertPaginator Paginator { get; set; }

        

    }

}
