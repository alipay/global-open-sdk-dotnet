using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.billing
{

public class AlipayTaxCreateTransactionResponse : AMSResponse
    {

        public AlipayTaxCreateTransactionResponse() { }

        

        public AlipayTaxCreateTransactionResponse( Result result , string taxCalculationId , string collectionId , string confirmedTime)
        {
            this.Result = result;
            this.TaxCalculationId = taxCalculationId;
            this.CollectionId = collectionId;
            this.ConfirmedTime = confirmedTime;
        }

            public Result Result { get; set; }
            public string TaxCalculationId { get; set; }
            public string CollectionId { get; set; }
            public string ConfirmedTime { get; set; }

        

    }

}
