using com.alipay.ams.api.response.billing;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.billing
{

public class AlipayInvoiceCreateViewLinkRequest : AMSRequest<AlipayInvoiceCreateViewLinkResponse>
    {

        public AlipayInvoiceCreateViewLinkRequest() { }

        

        public AlipayInvoiceCreateViewLinkRequest( string invoiceId , string invoiceRequestId , string paymentId , int? linkExpiryMinutes)
        {
            this.InvoiceId = invoiceId;
            this.InvoiceRequestId = invoiceRequestId;
            this.PaymentId = paymentId;
            this.LinkExpiryMinutes = linkExpiryMinutes;
        }

            public string InvoiceId { get; set; }
            public string InvoiceRequestId { get; set; }
            public string PaymentId { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public int? LinkExpiryMinutes { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/billing/invoice/createViewLink"; } 


    }

}
