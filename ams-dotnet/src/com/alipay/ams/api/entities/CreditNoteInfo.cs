using System.Collections.Generic;
using com.alipay.ams.api.entities;

namespace com.alipay.ams.api.entities
{
    public class CreditNoteInfo
    {
        public string CreditNoteId { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public Amount TotalAmount { get; set; }
        /// <summary>Saved planned original-method refund for refund-bearing POST_PAYMENT. Absent/null for note-only POST_PAYMENT and PRE_PAYMENT; does not prove completion.</summary>
        public Amount RefundAmount { get; set; }
        /// <summary>Saved refund progress: REFUND_INITIATED, REFUND_SUCCEEDED, or REFUND_FAILED. Absent/null before progress or for note-only notes; PRE_PAYMENT uses NOT_APPLICABLE where represented.</summary>
        public string RefundStatus { get; set; }
        /// <summary>Saved payment-system refund reference when obtained. Absent/null beforehand, for note-only POST_PAYMENT and PRE_PAYMENT; does not prove success.</summary>
        public string RefundId { get; set; }
        /// <summary>Original-method refund routing REFUND. Present when supplied at creation; otherwise absent/null.</summary>
        public string RefundDestination { get; set; }
        /// <summary>Structured reason: DUPLICATE, FRAUDULENT, ORDER_CHANGE, PRODUCT_UNSATISFACTORY, PRICE_ADJUSTMENT, or OTHER.</summary>
        public string Reason { get; set; }
        public string ReasonDescription { get; set; }
        public string Memo { get; set; }
        public string EffectiveDate { get; set; }
        public string IssuedAt { get; set; }
        public string RefundedAt { get; set; }
        public string VoidedAt { get; set; }
        public string CreatedAt { get; set; }
        public List<LineItem> Items { get; set; }
    }
}
