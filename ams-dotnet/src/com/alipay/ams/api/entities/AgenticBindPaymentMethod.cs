using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class AgenticBindPaymentMethod
    {

        public AgenticBindPaymentMethod() { }

        

        public AgenticBindPaymentMethod( string paymentMethodType , AgenticBindPaymentMethodDetail paymentMethodDetail)
        {
            this.PaymentMethodType = paymentMethodType;
            this.PaymentMethodDetail = paymentMethodDetail;
        }

            public string PaymentMethodType { get; set; }
            public AgenticBindPaymentMethodDetail PaymentMethodDetail { get; set; }

        

    }

}
