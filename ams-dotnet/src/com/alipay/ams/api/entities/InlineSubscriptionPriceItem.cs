using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class InlineSubscriptionPriceItem
    {

        public InlineSubscriptionPriceItem() { }

        

        public InlineSubscriptionPriceItem( string priceId , int? quantity , Amount paymentWithSpecifiedAmount)
        {
            this.PriceId = priceId;
            this.Quantity = quantity;
            this.PaymentWithSpecifiedAmount = paymentWithSpecifiedAmount;
        }

            public string PriceId { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public int? Quantity { get; set; }
            public Amount PaymentWithSpecifiedAmount { get; set; }

        

    }

}
