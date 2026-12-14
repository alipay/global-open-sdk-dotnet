using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class SubscriptionRetryConfig
    {

        public SubscriptionRetryConfig() { }

        

        public SubscriptionRetryConfig( SubscriptionRetryGroup card , SubscriptionRetryGroup nonCard , string subscriptionFinalStatus , string invoiceFinalStatus , string reactivationCondition)
        {
            this.Card = card;
            this.NonCard = nonCard;
            this.SubscriptionFinalStatus = subscriptionFinalStatus;
            this.InvoiceFinalStatus = invoiceFinalStatus;
            this.ReactivationCondition = reactivationCondition;
        }

            public SubscriptionRetryGroup Card { get; set; }
            public SubscriptionRetryGroup NonCard { get; set; }
            public string SubscriptionFinalStatus { get; set; }
            public string InvoiceFinalStatus { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string ReactivationCondition { get; set; }

        

    }

}
