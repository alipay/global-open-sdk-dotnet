using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.billing
{

public class AlipayMeterCreateAlertResponse : AMSResponse
    {

        public AlipayMeterCreateAlertResponse() { }

        

        public AlipayMeterCreateAlertResponse( Result result , string alertId , MeterAlert alert)
        {
            this.Result = result;
            this.AlertId = alertId;
            this.Alert = alert;
        }

            public Result Result { get; set; }
            public string AlertId { get; set; }
            public MeterAlert Alert { get; set; }

        

    }

}
