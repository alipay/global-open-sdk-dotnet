using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class AccountRiskSignal
    {

        public AccountRiskSignal() { }

        

        public AccountRiskSignal( string riskType , int? riskScore , string riskLevel)
        {
            this.RiskType = riskType;
            this.RiskScore = riskScore;
            this.RiskLevel = riskLevel;
        }

            public string RiskType { get; set; }
            public int? RiskScore { get; set; }
            public string RiskLevel { get; set; }

        

    }

}
