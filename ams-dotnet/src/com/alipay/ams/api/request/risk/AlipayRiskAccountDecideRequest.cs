using com.alipay.ams.api.response.risk;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.risk
{

public class AlipayRiskAccountDecideRequest : AMSRequest<AlipayRiskAccountDecideResponse>
    {

        public AlipayRiskAccountDecideRequest() { }

        

        public AlipayRiskAccountDecideRequest( string evaluationRequestId , string eventType , AccountRiskCustomer customer , AccountRiskEnv env)
        {
            this.EvaluationRequestId = evaluationRequestId;
            this.EventType = eventType;
            this.Customer = customer;
            this.Env = env;
        }

            public string EvaluationRequestId { get; set; }
            public string EventType { get; set; }
            public AccountRiskCustomer Customer { get; set; }
            public AccountRiskEnv Env { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/risk/accounts/decide"; } 


    }

}
