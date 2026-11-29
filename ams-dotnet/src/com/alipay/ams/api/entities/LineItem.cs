using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json.Serialization;
using com.alipay.ams.util;
    
namespace com.alipay.ams.api.entities
{

public class LineItem
    {

        public LineItem() { }

        

        public LineItem( string creditNoteItemId , string type , string invoiceItemId , string description , string quantity , Amount unitAmount , Amount itemAmount , Dictionary<string, string> metadata)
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
            /// <summary>Quantity credited in quantity mode, from 1 to 999. Serialized as a JSON integer.</summary>
            [JsonConverter(typeof(CreditNoteQuantityConverter))]
            public string Quantity { get; set; }
            public Amount UnitAmount { get; set; }
            public Amount ItemAmount { get; set; }
            public Dictionary<string, string> Metadata { get; set; }

            /// <summary>Money flow: C credits the customer; D debits the customer and subtracts itemAmount from the credit total.</summary>
            public string Direction { get; set; }

            /// <summary>Returns the quantity as a native integer.</summary>
            public int? GetQuantityValue()
            {
                return Quantity == null ? (int?)null : int.Parse(Quantity, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
            }

            /// <summary>Sets the quantity using a native integer.</summary>
            public void SetQuantityValue(int? quantityValue)
            {
                Quantity = quantityValue?.ToString(CultureInfo.InvariantCulture);
            }

        

    }

}
