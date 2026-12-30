using System;
using System.Collections.Generic;

namespace com.alipay.ams.api.entities
{
    public class ErrorEvent
    {
        public string ErrorCode { get; set; }

        public string IdempotencyKey { get; set; }

        /// <summary>
        /// The optional original event time in ISO 8601 UTC format with second precision,
        /// for example 2026-12-30T06:00:00Z. Omitted if the time is missing or cannot be parsed.
        /// </summary>
        public string EventTimestamp { get; set; }

        public EventPayload Payload { get; set; }
    }
}
