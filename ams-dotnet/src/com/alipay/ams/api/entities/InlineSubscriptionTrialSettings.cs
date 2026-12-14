using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class InlineSubscriptionTrialSettings
    {

        public InlineSubscriptionTrialSettings() { }

        

        public InlineSubscriptionTrialSettings( int? trialPeriodDays , string trialEnd)
        {
            this.TrialPeriodDays = trialPeriodDays;
            this.TrialEnd = trialEnd;
        }

            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public int? TrialPeriodDays { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string TrialEnd { get; set; }

        

    }

}
