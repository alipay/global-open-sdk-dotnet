using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class MeterAlert
    {

        public MeterAlert() { }

        

        public MeterAlert( string alertId , string alertName , string alertType , string recurrence , string status , string meterId , string meterName , long? threshold , string customerScope , string customerId , string customerName , string lastTriggerTime , string createTime , string updateTime)
        {
            this.AlertId = alertId;
            this.AlertName = alertName;
            this.AlertType = alertType;
            this.Recurrence = recurrence;
            this.Status = status;
            this.MeterId = meterId;
            this.MeterName = meterName;
            this.Threshold = threshold;
            this.CustomerScope = customerScope;
            this.CustomerId = customerId;
            this.CustomerName = customerName;
            this.LastTriggerTime = lastTriggerTime;
            this.CreateTime = createTime;
            this.UpdateTime = updateTime;
        }

            public string AlertId { get; set; }
            public string AlertName { get; set; }
            public string AlertType { get; set; }
            public string Recurrence { get; set; }
            public string Status { get; set; }
            public string MeterId { get; set; }
            public string MeterName { get; set; }
            public long? Threshold { get; set; }
            public string CustomerScope { get; set; }
            public string CustomerId { get; set; }
            public string CustomerName { get; set; }
            public string LastTriggerTime { get; set; }
            public string CreateTime { get; set; }
            public string UpdateTime { get; set; }

        

    }

}
