using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class BatchPaymentOrder
    {

        public BatchPaymentOrder() { }

        

        public BatchPaymentOrder( string paymentRequestId , string referenceOrderId , string orderDescription , Amount orderAmount , SettlementStrategy settlementStrategy , Merchant merchant , Buyer buyer)
        {
            this.PaymentRequestId = paymentRequestId;
            this.ReferenceOrderId = referenceOrderId;
            this.OrderDescription = orderDescription;
            this.OrderAmount = orderAmount;
            this.SettlementStrategy = settlementStrategy;
            this.Merchant = merchant;
            this.Buyer = buyer;
        }

            public string PaymentRequestId { get; set; }
            public string ReferenceOrderId { get; set; }
            public string OrderDescription { get; set; }
            public Amount OrderAmount { get; set; }
            public SettlementStrategy SettlementStrategy { get; set; }
            public Merchant Merchant { get; set; }
            public Buyer Buyer { get; set; }

        

    }

}
