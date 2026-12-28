using com.alipay.ams.api.response.risk;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.risk
{

public class AlipayRiskSendAccountResultRequest : AMSRequest<AlipayRiskSendAccountResultResponse>
    {

        public AlipayRiskSendAccountResultRequest() { }

        

        public AlipayRiskSendAccountResultRequest( string evaluationRequestId , string merchantAction)
        {
            this.EvaluationRequestId = evaluationRequestId;
            this.MerchantAction = merchantAction;
        }

            public string EvaluationRequestId { get; set; }
            public string MerchantAction { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/risk/accounts/sendAccountResult"; } 


    }

}
