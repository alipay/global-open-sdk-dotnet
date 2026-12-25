using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.billing
{

public class AlipayMeterEventSummaryInquireListResponse : AMSResponse
    {

        public AlipayMeterEventSummaryInquireListResponse() { }

        

        public AlipayMeterEventSummaryInquireListResponse( Result result , bool? hasMore , List<MeterEventSummary> meterEventSummaries)
        {
            this.Result = result;
            this.HasMore = hasMore;
            this.MeterEventSummaries = meterEventSummaries;
        }

            public Result Result { get; set; }
            public bool? HasMore { get; set; }
            public List<MeterEventSummary> MeterEventSummaries { get; set; }

        

    }

}
