using com.alipay.ams.api.entities;

namespace com.alipay.ams.api.request.notify
{
    public class AlipayCreditNoteNotify : AlipayNotify
    {

        /// <summary>
        /// Legacy payload notification ID. Delivery deduplication uses outer envelope notify_id.
        /// </summary>
        public string NotifyId { get; set; }

        /// <summary>
        /// Merchant-assigned creation request ID shared across lifecycle events. Use it for correlation, not delivery deduplication.
        /// </summary>
        public string CreditNoteRequestId { get; set; }
        public string CreditNoteNotificationType { get; set; }
        public string CustomerId { get; set; }
        public CreditNoteInfo CreditNote { get; set; }
        public NotifyInvoiceInfo Invoice { get; set; }
    }
}
