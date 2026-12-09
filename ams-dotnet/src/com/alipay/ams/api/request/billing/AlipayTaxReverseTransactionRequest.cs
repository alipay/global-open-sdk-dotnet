using com.alipay.ams.api.response.billing;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.billing
{

public class AlipayTaxReverseTransactionRequest : AMSRequest<AlipayTaxReverseTransactionResponse>
    {

        public AlipayTaxReverseTransactionRequest() { }

        

        public AlipayTaxReverseTransactionRequest( string taxCalculationId , string refundRequestId , string refundReference , Amount refundedAmount , string refundedTime , string pspName)
        {
            this.TaxCalculationId = taxCalculationId;
            this.RefundRequestId = refundRequestId;
            this.RefundReference = refundReference;
            this.RefundedAmount = refundedAmount;
            this.RefundedTime = refundedTime;
            this.PspName = pspName;
        }

            public string TaxCalculationId { get; set; }
            public string RefundRequestId { get; set; }
            public string RefundReference { get; set; }
            public Amount RefundedAmount { get; set; }
            public string RefundedTime { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string PspName { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/tax/reverseTransaction"; } 


    }

}
