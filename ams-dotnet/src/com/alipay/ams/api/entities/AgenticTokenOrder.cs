using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class AgenticTokenOrder
    {

        public AgenticTokenOrder() { }

        

        public AgenticTokenOrder( Amount paymentAmount , AgenticOrderMerchant merchant , List<AgenticGoods> goods , string referenceOrderId)
        {
            this.PaymentAmount = paymentAmount;
            this.Merchant = merchant;
            this.Goods = goods;
            this.ReferenceOrderId = referenceOrderId;
        }

            public Amount PaymentAmount { get; set; }
            public AgenticOrderMerchant Merchant { get; set; }
            public List<AgenticGoods> Goods { get; set; }
            public string ReferenceOrderId { get; set; }

        

    }

}
