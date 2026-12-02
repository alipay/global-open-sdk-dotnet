using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class AgenticAccountAgentInfo
    {

        public AgenticAccountAgentInfo() { }

        

        public AgenticAccountAgentInfo( string agentId)
        {
            this.AgentId = agentId;
        }

            public string AgentId { get; set; }

        

    }

}
