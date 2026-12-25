using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class MeterEventSummary
    {

        public MeterEventSummary() { }

        

        public MeterEventSummary( string summaryId , string meterId , string aggregatedValue , string startDateTime , string endDateTime)
        {
            this.SummaryId = summaryId;
            this.MeterId = meterId;
            this.AggregatedValue = aggregatedValue;
            this.StartDateTime = startDateTime;
            this.EndDateTime = endDateTime;
        }

            public string SummaryId { get; set; }
            public string MeterId { get; set; }
            public string AggregatedValue { get; set; }
            public string StartDateTime { get; set; }
            public string EndDateTime { get; set; }

        

    }

}
