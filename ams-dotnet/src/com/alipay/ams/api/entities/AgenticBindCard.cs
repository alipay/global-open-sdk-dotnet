using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class AgenticBindCard
    {

        public AgenticBindCard() { }

        

        public AgenticBindCard( string cardNo , string cvv , string expiryMonth , string expiryYear , string cardBrand)
        {
            this.CardNo = cardNo;
            this.Cvv = cvv;
            this.ExpiryMonth = expiryMonth;
            this.ExpiryYear = expiryYear;
            this.CardBrand = cardBrand;
        }

            public string CardNo { get; set; }
            public string Cvv { get; set; }
            public string ExpiryMonth { get; set; }
            public string ExpiryYear { get; set; }
            public string CardBrand { get; set; }

        

    }

}
