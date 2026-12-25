using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.billing
{

public class AlipayMeterEventAdjustmentCreateResponse : AMSResponse
    {

        public AlipayMeterEventAdjustmentCreateResponse() { }

        

        public AlipayMeterEventAdjustmentCreateResponse( Result result , string adjustmentId , string eventName , string customerId , string type , MeterEventCancel cancel , string status , string createdTime , List<string> invoiceIds , List<MeterAdjustmentInvoiceItem> invoiceItems)
        {
            this.Result = result;
            this.AdjustmentId = adjustmentId;
            this.EventName = eventName;
            this.CustomerId = customerId;
            this.Type = type;
            this.Cancel = cancel;
            this.Status = status;
            this.CreatedTime = createdTime;
            this.InvoiceIds = invoiceIds;
            this.InvoiceItems = invoiceItems;
        }

            public Result Result { get; set; }
            public string AdjustmentId { get; set; }
            public string EventName { get; set; }
            public string CustomerId { get; set; }
            public string Type { get; set; }
            public MeterEventCancel Cancel { get; set; }
            public string Status { get; set; }
            public string CreatedTime { get; set; }
            public List<string> InvoiceIds { get; set; }
            public List<MeterAdjustmentInvoiceItem> InvoiceItems { get; set; }

        

    }

}
