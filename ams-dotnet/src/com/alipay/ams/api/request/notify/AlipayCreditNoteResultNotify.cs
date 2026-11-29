using com.alipay.ams.api.entities;

namespace com.alipay.ams.api.request.notify
{
    /// <summary>CREDIT_NOTE_RESULT payload. Delivery notify_id belongs to the outer envelope.</summary>
    public class AlipayCreditNoteResultNotify : AlipayNotify
    {
        /// <summary>Merchant credit note creation request ID shared by all events for a credit note. Deduplicate deliveries using outer notify_id.</summary>
        public string CreditNoteRequestId { get; set; }

        /// <summary>Lifecycle event: CREATED, VOIDED, REFUND_SUCCEEDED, or REFUND_FAILED.</summary>
        public string CreditNoteNotificationType { get; set; }

        /// <summary>Customer ID associated with the credit note.</summary>
        public string CustomerId { get; set; }

        /// <summary>Credit note notification projection. Detail-only merchant metadata is not included.</summary>
        public CreditNoteNotificationInfo CreditNote { get; set; }

        /// <summary>Associated invoice context and cumulative credit note amounts, captured at the event time.</summary>
        public NotifyInvoiceInfo Invoice { get; set; }
    }
}

