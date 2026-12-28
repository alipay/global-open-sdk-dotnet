using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.risk
{

public class AlipayRiskSendAccountResultResponse : AMSResponse
    {

        public AlipayRiskSendAccountResultResponse() { }

        

        public AlipayRiskSendAccountResultResponse( Result result)
        {
            this.Result = result;
        }

            public Result Result { get; set; }

        

    }

}
