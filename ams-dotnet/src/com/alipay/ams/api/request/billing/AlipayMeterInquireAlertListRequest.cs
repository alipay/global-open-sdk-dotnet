using com.alipay.ams.api.response.billing;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.billing
{

public class AlipayMeterInquireAlertListRequest : AMSRequest<AlipayMeterInquireAlertListResponse>
    {

        public AlipayMeterInquireAlertListRequest() { }

        

        public AlipayMeterInquireAlertListRequest( int? currentPage , int? pageSize , string meterId , string status , string alertType , string lastTriggeredStartTime , string lastTriggeredEndTime)
        {
            this.CurrentPage = currentPage;
            this.PageSize = pageSize;
            this.MeterId = meterId;
            this.Status = status;
            this.AlertType = alertType;
            this.LastTriggeredStartTime = lastTriggeredStartTime;
            this.LastTriggeredEndTime = lastTriggeredEndTime;
        }

            public int? CurrentPage { get; set; }
            public int? PageSize { get; set; }
            public string MeterId { get; set; }
            public string Status { get; set; }
            public string AlertType { get; set; }
            public string LastTriggeredStartTime { get; set; }
            public string LastTriggeredEndTime { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/meter/inquireAlertList"; } 


    }

}
