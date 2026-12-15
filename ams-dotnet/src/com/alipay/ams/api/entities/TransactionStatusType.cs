using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public enum TransactionStatusType
    {
            SUCCESS,
            FAIL,
            PROCESSING,
            CANCELLED,
            PENDING,
            AUTHED_EXPIRED,
    }
}
