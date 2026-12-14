using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class AgenticBindPaymentMethodDetail
    {

        public AgenticBindPaymentMethodDetail() { }

        

        public AgenticBindPaymentMethodDetail( AgenticBindCard card , string cardToken)
        {
            this.Card = card;
            this.CardToken = cardToken;
        }

            public AgenticBindCard Card { get; set; }
            public string CardToken { get; set; }

        

    }

}
