using com.alipay.ams.api.entities;

namespace com.alipay.ams.api.request.notify
{
    public class AlipayCreditNoteNotify : AlipayNotify
    {
        /// <summary>Legacy payload notification ID. Current delivery deduplication uses notify_id in the outer envelope.</summary>
        public string NotifyId { get; set; }
        /// <summary>Merchant credit note creation request ID shared by all lifecycle events. Used for correlation; deduplicate deliveries with outer notify_id.</summary>
        public string CreditNoteRequestId { get; set; }
        public string CreditNoteNotificationType { get; set; }
        public string CustomerId { get; set; }
        public CreditNoteInfo CreditNote { get; set; }
        public NotifyInvoiceInfo Invoice { get; set; }
    }
}
