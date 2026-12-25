using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class MeterAdjustmentInvoiceItem
    {

        public MeterAdjustmentInvoiceItem() { }

        

        public MeterAdjustmentInvoiceItem( string invoiceId , string meterId)
        {
            this.InvoiceId = invoiceId;
            this.MeterId = meterId;
        }

            public string InvoiceId { get; set; }
            public string MeterId { get; set; }

        

    }

}
