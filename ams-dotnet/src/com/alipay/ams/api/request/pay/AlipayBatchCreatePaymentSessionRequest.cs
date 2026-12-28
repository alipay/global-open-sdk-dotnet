using com.alipay.ams.api.response.pay;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.pay
{

public class AlipayBatchCreatePaymentSessionRequest : AMSRequest<AlipayBatchCreatePaymentSessionResponse>
    {

        public AlipayBatchCreatePaymentSessionRequest() { }

        

        public AlipayBatchCreatePaymentSessionRequest( string batchPaymentRequestId , string productCode , PaymentMethod paymentMethod , Amount paymentAmount , string merchantAccountId , Env env , string paymentRedirectUrl , string paymentNotifyUrl , List<BatchPaymentOrder> orderList)
        {
            this.BatchPaymentRequestId = batchPaymentRequestId;
            this.ProductCode = productCode;
            this.PaymentMethod = paymentMethod;
            this.PaymentAmount = paymentAmount;
            this.MerchantAccountId = merchantAccountId;
            this.Env = env;
            this.PaymentRedirectUrl = paymentRedirectUrl;
            this.PaymentNotifyUrl = paymentNotifyUrl;
            this.OrderList = orderList;
        }

            public string BatchPaymentRequestId { get; set; }
            public string ProductCode { get; set; }
            public PaymentMethod PaymentMethod { get; set; }
            public Amount PaymentAmount { get; set; }
            public string MerchantAccountId { get; set; }
            public Env Env { get; set; }
            public string PaymentRedirectUrl { get; set; }
            public string PaymentNotifyUrl { get; set; }
            public List<BatchPaymentOrder> OrderList { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/payments/batchCreatePaymentSession"; } 


    }

}
