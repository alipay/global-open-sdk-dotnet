using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class InlineCreatedSubscriptionItem
    {

        public InlineCreatedSubscriptionItem() { }

        

        public InlineCreatedSubscriptionItem( string itemId , string priceId , string quantity)
        {
            this.ItemId = itemId;
            this.PriceId = priceId;
            this.Quantity = quantity;
        }

            public string ItemId { get; set; }
            public string PriceId { get; set; }
            public string Quantity { get; set; }

        

    }

}
