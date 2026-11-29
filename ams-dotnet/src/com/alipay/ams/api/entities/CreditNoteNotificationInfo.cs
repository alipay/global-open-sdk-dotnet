using System.Collections.Generic;

namespace com.alipay.ams.api.entities
{
    /// <summary>Credit note projection for current lifecycle notifications.</summary>
    public class CreditNoteNotificationInfo
    {
        /// <summary>Antom credit note identifier.</summary>
        public string CreditNoteId { get; set; }

        /// <summary>Credit note type: PRE_PAYMENT against an OPEN invoice, or POST_PAYMENT against a PAID invoice.</summary>
        public string Type { get; set; }

        /// <summary>Credit note state: ISSUED, PROCESSING, REFUNDED, REFUND_FAILED, or VOIDED.</summary>
        public string Status { get; set; }

        /// <summary>Total credit amount in minor currency units.</summary>
        public Amount TotalAmount { get; set; }

        /// <summary>Saved planned original-method refund for refund-bearing POST_PAYMENT; absent/null for note-only POST_PAYMENT and PRE_PAYMENT. This amount does not prove completion.</summary>
        public Amount RefundAmount { get; set; }

        /// <summary>Saved refund progress: REFUND_INITIATED, REFUND_SUCCEEDED, or REFUND_FAILED. Absent/null before progress or for note-only notes; PRE_PAYMENT uses NOT_APPLICABLE where represented.</summary>
        public string RefundStatus { get; set; }

        /// <summary>Saved payment-system refund reference when obtained; absent/null beforehand, for note-only POST_PAYMENT and PRE_PAYMENT. A reference alone does not prove success.</summary>
        public string RefundId { get; set; }

        /// <summary>Original-method refund routing REFUND. Present when provided at creation; otherwise absent/null.</summary>
        public string RefundDestination { get; set; }

        /// <summary>Structured reason: DUPLICATE, FRAUDULENT, ORDER_CHANGE, PRODUCT_UNSATISFACTORY, PRICE_ADJUSTMENT, or OTHER.</summary>
        public string Reason { get; set; }

        /// <summary>Merchant-authored free-text reason; may contain merchant-controlled PII.</summary>
        public string ReasonDescription { get; set; }

        /// <summary>Merchant-authored customer-visible credit note PDF note; may contain merchant-controlled PII.</summary>
        public string Memo { get; set; }

        /// <summary>Effective date as ISO 8601 UTC midnight text.</summary>
        public string EffectiveDate { get; set; }

        /// <summary>ISO 8601 timestamp when the credit note was issued.</summary>
        public string IssuedAt { get; set; }

        /// <summary>ISO 8601 timestamp when refund was confirmed, present when status is REFUNDED.</summary>
        public string RefundedAt { get; set; }

        /// <summary>ISO 8601 timestamp when voided, present when status is VOIDED.</summary>
        public string VoidedAt { get; set; }

        /// <summary>ISO 8601 creation timestamp shared by all events for a credit note. Order lifecycle events using outer notify_time.</summary>
        public string CreatedAt { get; set; }

        /// <summary>Credit note line items; [] when none, maximum 100.</summary>
        public List<CreditNoteNotificationItem> Items { get; set; }
    }
}

