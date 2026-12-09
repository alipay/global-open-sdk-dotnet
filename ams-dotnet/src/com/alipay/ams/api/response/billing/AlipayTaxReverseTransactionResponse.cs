using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.billing
{

public class AlipayTaxReverseTransactionResponse : AMSResponse
    {

        public AlipayTaxReverseTransactionResponse() { }

        

        public AlipayTaxReverseTransactionResponse( Result result , string taxCalculationId , string refundRequestId , string refundConfirmationId , Amount refundedAmount , Amount refundedTaxAmount , string confirmedTime)
        {
            this.Result = result;
            this.TaxCalculationId = taxCalculationId;
            this.RefundRequestId = refundRequestId;
            this.RefundConfirmationId = refundConfirmationId;
            this.RefundedAmount = refundedAmount;
            this.RefundedTaxAmount = refundedTaxAmount;
            this.ConfirmedTime = confirmedTime;
        }

            public Result Result { get; set; }
            public string TaxCalculationId { get; set; }
            public string RefundRequestId { get; set; }
            public string RefundConfirmationId { get; set; }
            public Amount RefundedAmount { get; set; }
            public Amount RefundedTaxAmount { get; set; }
            public string ConfirmedTime { get; set; }

        

    }

}
