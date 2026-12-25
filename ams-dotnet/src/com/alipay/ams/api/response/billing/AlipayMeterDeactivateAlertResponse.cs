using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.billing
{

public class AlipayMeterDeactivateAlertResponse : AMSResponse
    {

        public AlipayMeterDeactivateAlertResponse() { }

        

        public AlipayMeterDeactivateAlertResponse( Result result , string alertId , string status)
        {
            this.Result = result;
            this.AlertId = alertId;
            this.Status = status;
        }

            public Result Result { get; set; }
            public string AlertId { get; set; }
            public string Status { get; set; }

        

    }

}
