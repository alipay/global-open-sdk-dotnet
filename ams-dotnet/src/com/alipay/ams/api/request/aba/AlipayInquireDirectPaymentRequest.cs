using com.alipay.ams.api.response.aba;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.aba
{

public class AlipayInquireDirectPaymentRequest : AMSRequest<AlipayInquireDirectPaymentResponse>
    {

        public AlipayInquireDirectPaymentRequest() { }

        

        public AlipayInquireDirectPaymentRequest( string paymentId , string paymentRequestId , string merchantAccountId)
        {
            this.PaymentId = paymentId;
            this.PaymentRequestId = paymentRequestId;
            this.MerchantAccountId = merchantAccountId;
        }

            public string PaymentId { get; set; }
            public string PaymentRequestId { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string MerchantAccountId { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/aba/funds/inquireDirectPayment"; } 


    }

}
