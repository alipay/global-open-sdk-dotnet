using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class MeterEventCancel
    {

        public MeterEventCancel() { }

        

        public MeterEventCancel( string idempotencyKey)
        {
            this.IdempotencyKey = idempotencyKey;
        }

            public string IdempotencyKey { get; set; }

        

    }

}
