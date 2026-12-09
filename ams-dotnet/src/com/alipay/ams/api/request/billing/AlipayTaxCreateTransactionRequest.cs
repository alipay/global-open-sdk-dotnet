using com.alipay.ams.api.response.billing;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.billing
{

public class AlipayTaxCreateTransactionRequest : AMSRequest<AlipayTaxCreateTransactionResponse>
    {

        public AlipayTaxCreateTransactionRequest() { }

        

        public AlipayTaxCreateTransactionRequest( string taxCalculationId , string paymentReference , Amount paidAmount , string paidTime , string pspName)
        {
            this.TaxCalculationId = taxCalculationId;
            this.PaymentReference = paymentReference;
            this.PaidAmount = paidAmount;
            this.PaidTime = paidTime;
            this.PspName = pspName;
        }

            public string TaxCalculationId { get; set; }
            public string PaymentReference { get; set; }
            public Amount PaidAmount { get; set; }
            public string PaidTime { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string PspName { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/tax/createTransaction"; } 


    }

}
