using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class AgenticSessionOrder
    {

        public AgenticSessionOrder() { }

        

        public AgenticSessionOrder( Amount paymentAmount , AgenticOrderMerchant merchant , List<AgenticGoods> goods , string checkoutJwt , string referenceOrderId)
        {
            this.PaymentAmount = paymentAmount;
            this.Merchant = merchant;
            this.Goods = goods;
            this.CheckoutJwt = checkoutJwt;
            this.ReferenceOrderId = referenceOrderId;
        }

            public Amount PaymentAmount { get; set; }
            public AgenticOrderMerchant Merchant { get; set; }
            public List<AgenticGoods> Goods { get; set; }
            public string CheckoutJwt { get; set; }
            public string ReferenceOrderId { get; set; }

        

    }

}
