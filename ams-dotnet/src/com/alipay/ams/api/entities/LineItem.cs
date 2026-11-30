using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class LineItem
    {

        public LineItem() { }

        

        public LineItem( string creditNoteItemId , string type , string invoiceItemId , string description , int? quantity , Amount unitAmount , Amount itemAmount , Dictionary<string, string> metadata)
        {
            this.CreditNoteItemId = creditNoteItemId;
            this.Type = type;
            this.InvoiceItemId = invoiceItemId;
            this.Description = description;
            this.Quantity = quantity;
            this.UnitAmount = unitAmount;
            this.ItemAmount = itemAmount;
            this.Metadata = metadata;
        }

            public string CreditNoteItemId { get; set; }
            public string Type { get; set; }
            public string InvoiceItemId { get; set; }
            public string Description { get; set; }

            /// <summary>
            /// Quantity credited, from 1 to 999. Present only in quantity mode.
            /// </summary>
            public int? Quantity { get; set; }
            public Amount UnitAmount { get; set; }
            public Amount ItemAmount { get; set; }
            public Dictionary<string, string> Metadata { get; set; }

            /// <summary>
            /// Money flow: C credits the customer; D debits the customer and subtracts itemAmount from the total.
            /// </summary>
            public string Direction { get; set; }

        

    }

}
