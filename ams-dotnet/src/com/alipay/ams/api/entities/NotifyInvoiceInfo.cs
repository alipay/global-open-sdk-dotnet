using com.alipay.ams.api.entities;

namespace com.alipay.ams.api.entities
{
    public class NotifyInvoiceInfo
    {
        public string InvoiceId { get; set; }

        /// <summary>
        /// Invoice lifecycle: DRAFT, OPEN, PAID, UNCOLLECTIBLE, or VOID. Typically OPEN for PRE_PAYMENT and PAID for POST_PAYMENT.
        /// </summary>
        public string InvoiceStatus { get; set; }
        public Amount OriginalAmount { get; set; }
        public Amount PrePaymentCreditNotesAmount { get; set; }

        /// <summary>
        /// Cumulative non-voided POST_PAYMENT credit-note amount, including processing/failed refunds until voided. Not the successfully refunded total; does not alter invoice total.
        /// </summary>
        public Amount PostPaymentCreditNotesAmount { get; set; }
        public Amount AdjustedAmount { get; set; }
    }
}
