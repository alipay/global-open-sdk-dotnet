using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.pay
{

public class AlipayBatchCreatePaymentSessionResponse : AMSResponse
    {

        public AlipayBatchCreatePaymentSessionResponse() { }

        

        public AlipayBatchCreatePaymentSessionResponse( Result result , string paymentSessionId , string paymentSessionData , string paymentSessionExpiryTime , string normalUrl)
        {
            this.Result = result;
            this.PaymentSessionId = paymentSessionId;
            this.PaymentSessionData = paymentSessionData;
            this.PaymentSessionExpiryTime = paymentSessionExpiryTime;
            this.NormalUrl = normalUrl;
        }

            public Result Result { get; set; }
            public string PaymentSessionId { get; set; }
            public string PaymentSessionData { get; set; }
            public string PaymentSessionExpiryTime { get; set; }
            public string NormalUrl { get; set; }

        

    }

}
