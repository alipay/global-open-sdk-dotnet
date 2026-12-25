using com.alipay.ams.api.response.billing;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.billing
{

public class AlipayMeterEventSummaryInquireListRequest : AMSRequest<AlipayMeterEventSummaryInquireListResponse>
    {

        public AlipayMeterEventSummaryInquireListRequest() { }

        

        public AlipayMeterEventSummaryInquireListRequest( string meterId , string customerId , string startDateTime , string endDateTime , string valueGroupingWindow , int? limit , string startingAfter , string endingBefore)
        {
            this.MeterId = meterId;
            this.CustomerId = customerId;
            this.StartDateTime = startDateTime;
            this.EndDateTime = endDateTime;
            this.ValueGroupingWindow = valueGroupingWindow;
            this.Limit = limit;
            this.StartingAfter = startingAfter;
            this.EndingBefore = endingBefore;
        }

            public string MeterId { get; set; }
            public string CustomerId { get; set; }
            public string StartDateTime { get; set; }
            public string EndDateTime { get; set; }
            public string ValueGroupingWindow { get; set; }
            public int? Limit { get; set; }
            public string StartingAfter { get; set; }
            public string EndingBefore { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/meter/eventSummary/inquireList"; } 


    }

}
