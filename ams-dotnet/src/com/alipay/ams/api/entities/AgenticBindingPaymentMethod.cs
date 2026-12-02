using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class AgenticBindingPaymentMethod
    {

        public AgenticBindingPaymentMethod() { }

        

        public AgenticBindingPaymentMethod( string paymentMethodType , string selectedCardBrand)
        {
            this.PaymentMethodType = paymentMethodType;
            this.SelectedCardBrand = selectedCardBrand;
        }

            public string PaymentMethodType { get; set; }
            public string SelectedCardBrand { get; set; }

        

    }

}
