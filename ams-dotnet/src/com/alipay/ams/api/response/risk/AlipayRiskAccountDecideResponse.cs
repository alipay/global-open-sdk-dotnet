using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.risk
{

public class AlipayRiskAccountDecideResponse : AMSResponse
    {

        public AlipayRiskAccountDecideResponse() { }

        

        public AlipayRiskAccountDecideResponse( Result result , string decision , List<AccountRiskSignal> accountRiskSignals)
        {
            this.Result = result;
            this.Decision = decision;
            this.AccountRiskSignals = accountRiskSignals;
        }

            public Result Result { get; set; }
            public string Decision { get; set; }
            public List<AccountRiskSignal> AccountRiskSignals { get; set; }

        

    }

}
