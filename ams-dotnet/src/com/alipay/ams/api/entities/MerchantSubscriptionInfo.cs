using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class MerchantSubscriptionInfo
    {

        public MerchantSubscriptionInfo() { }

        

        public MerchantSubscriptionInfo( PeriodRule periodRule)
        {
            this.PeriodRule = periodRule;
        }

            public PeriodRule PeriodRule { get; set; }

        

    }

}
