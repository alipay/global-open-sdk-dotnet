using com.alipay.ams.api.entities;

namespace com.alipay.ams.api.request.notify
{
    /// <summary>Legacy notification entry. Use AlipayCreditNoteResultNotify for the current payload contract.</summary>
    public class AlipayCreditNoteNotify : AlipayNotify
    {
        /// <summary>Legacy property. Current delivery notify_id belongs to the outer envelope, not the payload.</summary>
        public string NotifyId { get; set; }
        public string CreditNoteRequestId { get; set; }
        public string CreditNoteNotificationType { get; set; }
        public string CustomerId { get; set; }
        public CreditNoteInfo CreditNote { get; set; }
        public NotifyInvoiceInfo Invoice { get; set; }
    }
}
