using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class InlineSubscriptionCustomerDetails
    {

        public InlineSubscriptionCustomerDetails() { }

        

        public InlineSubscriptionCustomerDetails( InlineSubscriptionAddress billingAddress , InlineSubscriptionAddress shippingAddress)
        {
            this.BillingAddress = billingAddress;
            this.ShippingAddress = shippingAddress;
        }

            public InlineSubscriptionAddress BillingAddress { get; set; }
            public InlineSubscriptionAddress ShippingAddress { get; set; }

        

    }

}
