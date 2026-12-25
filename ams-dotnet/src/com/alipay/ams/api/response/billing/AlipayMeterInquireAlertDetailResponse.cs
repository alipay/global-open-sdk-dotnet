using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.billing
{

public class AlipayMeterInquireAlertDetailResponse : AMSResponse
    {

        public AlipayMeterInquireAlertDetailResponse() { }

        

        public AlipayMeterInquireAlertDetailResponse( Result result , MeterAlert alert)
        {
            this.Result = result;
            this.Alert = alert;
        }

            public Result Result { get; set; }
            public MeterAlert Alert { get; set; }

        

    }

}
