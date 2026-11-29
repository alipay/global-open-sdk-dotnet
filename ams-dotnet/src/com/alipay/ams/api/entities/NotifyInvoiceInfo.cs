using com.alipay.ams.api.entities;

namespace com.alipay.ams.api.entities
{
    public class NotifyInvoiceInfo
    {
        public string InvoiceId { get; set; }
        public string InvoiceStatus { get; set; }
        public Amount OriginalAmount { get; set; }
        public Amount PrePaymentCreditNotesAmount { get; set; }
        /// <summary>Cumulative non-voided POST_PAYMENT credit note amount, including processing and failed refunds until voided; not the successfully refunded amount. Quoted zero when none.</summary>
        public Amount PostPaymentCreditNotesAmount { get; set; }
        public Amount AdjustedAmount { get; set; }
    }
}
