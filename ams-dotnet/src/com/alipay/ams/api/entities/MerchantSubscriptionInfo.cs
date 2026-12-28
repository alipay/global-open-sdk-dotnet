using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class MerchantSubscriptionInfo
    {
    public MerchantSubscriptionInfo(PeriodRule periodRule) { this.PeriodRule = periodRule; }


        public MerchantSubscriptionInfo() { }

        

        public MerchantSubscriptionInfo( PeriodRule periodRule , bool? isAuthorizationAndPay , Amount singleAmount , Amount totalAmount , int? totalPaymentTime)
        {
            this.PeriodRule = periodRule;
            this.IsAuthorizationAndPay = isAuthorizationAndPay;
            this.SingleAmount = singleAmount;
            this.TotalAmount = totalAmount;
            this.TotalPaymentTime = totalPaymentTime;
        }

            public PeriodRule PeriodRule { get; set; }
            public bool? IsAuthorizationAndPay { get; set; }
            public Amount SingleAmount { get; set; }
            public Amount TotalAmount { get; set; }
            public int? TotalPaymentTime { get; set; }

        

    }

}
