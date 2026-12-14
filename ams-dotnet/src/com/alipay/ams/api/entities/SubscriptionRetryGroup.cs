using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class SubscriptionRetryGroup
    {

        public SubscriptionRetryGroup() { }

        

        public SubscriptionRetryGroup( bool? enabled , List<int?> intervalsDays)
        {
            this.Enabled = enabled;
            this.IntervalsDays = intervalsDays;
        }

            public bool? Enabled { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public List<int?> IntervalsDays { get; set; }

        

    }

}
