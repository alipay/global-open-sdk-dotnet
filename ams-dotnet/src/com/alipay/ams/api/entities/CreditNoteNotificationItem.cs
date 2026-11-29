namespace com.alipay.ams.api.entities
{
    /// <summary>Credit note line item for current lifecycle notifications.</summary>
    public class CreditNoteNotificationItem
    {
        /// <summary>Credit note item business identifier.</summary>
        public string CreditNoteItemId { get; set; }

        /// <summary>Line item type: INVOICE_LINE_ITEM or CUSTOM_LINE_ITEM.</summary>
        public string Type { get; set; }

        /// <summary>Referenced invoice item ID, present only for INVOICE_LINE_ITEM.</summary>
        public string InvoiceItemId { get; set; }

        /// <summary>Line item description; required for CUSTOM_LINE_ITEM.</summary>
        public string Description { get; set; }

        /// <summary>Quantity credited, from 1 to 999; present only in quantity mode.</summary>
        public int? Quantity { get; set; }

        /// <summary>Money flow: C credits the customer; D debits the customer. Always populated; service defaults to C at creation. D itemAmount is subtracted from the credit total.</summary>
        public string Direction { get; set; }

        /// <summary>Unit amount in quantity mode: system-resolved for INVOICE_LINE_ITEM, merchant-supplied for CUSTOM_LINE_ITEM.</summary>
        public Amount UnitAmount { get; set; }

        /// <summary>Line item amount; quantity mode derives unitAmount times quantity. D items subtract this magnitude from the credit total.</summary>
        public Amount ItemAmount { get; set; }
    }
}

