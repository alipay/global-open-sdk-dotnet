using com.alipay.ams.api.response.billing;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.billing
{

public class AlipayMeterInquireAlertDetailRequest : AMSRequest<AlipayMeterInquireAlertDetailResponse>
    {

        public AlipayMeterInquireAlertDetailRequest() { }

        

        public AlipayMeterInquireAlertDetailRequest( string alertId)
        {
            this.AlertId = alertId;
        }

            public string AlertId { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/meter/inquireAlertDetail"; } 


    }

}
