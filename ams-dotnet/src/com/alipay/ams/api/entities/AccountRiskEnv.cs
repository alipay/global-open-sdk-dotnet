using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class AccountRiskEnv
    {

        public AccountRiskEnv() { }

        

        public AccountRiskEnv( string terminalType , string deviceTokenId , string clientIp)
        {
            this.TerminalType = terminalType;
            this.DeviceTokenId = deviceTokenId;
            this.ClientIp = clientIp;
        }

            public string TerminalType { get; set; }
            public string DeviceTokenId { get; set; }
            public string ClientIp { get; set; }

        

    }

}
