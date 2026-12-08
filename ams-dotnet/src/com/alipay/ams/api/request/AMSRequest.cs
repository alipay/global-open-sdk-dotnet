using System;
using System.Collections.Generic;
using System.Text.Json;
using com.alipay.ams.api.response;
using com.alipay.ams.util;

namespace com.alipay.ams.api.request
{
    public abstract class AMSRequest<TAMSResponse>
        where TAMSResponse : AMSResponse
    {
        public abstract string GetRequestURI();

        public virtual String BuildBody()
        {
            validate();
            var body = JsonSerializer.Serialize(this, this.GetType(), JsonSerializerOptionsFactory.WriteNotIndented);
            return PayDeclarationSerializer.Apply(GetRequestURI(), body);
        }

        public virtual void validate(){}

        public Dictionary<string, string> BuildRequestHeader(string clientId, string agentToken, string privateKey)
        {
            var headers = new Dictionary<string, string>();

            var requestTime = DateTime.UtcNow.ToString("o"); 
            headers.Add("client-id", clientId);
            headers.Add("signature", "algorithm=RSA256,keyVersion=1,signature=" + SignatureUtil.sign(BuildRequestUrl(clientId,GetRequestURI()), clientId, requestTime, privateKey, BuildBody()));

            if(agentToken != null)
            {
                headers.Add("Agent-Token", agentToken);
            }
            

            headers.Add("request-time", requestTime);
            headers.Add("User-Agent", com.alipay.ams.api.SdkVersion.UserAgent);
            headers.Add("X-sdkVersion", "ams-dotnet.20201113");

            Dictionary<String, String> extraHeaders = GetExtraHeaders();
            if (extraHeaders != null)
            {
                foreach(var extHeader in extraHeaders)
                {
                    headers.Add(extHeader.Key, extHeader.Value);
                }
            }

            return headers;
        }

        protected Dictionary<string, string> GetExtraHeaders() {
            return null;
        }


        public override string ToString()
        {
            return JsonSerializer.Serialize(this, this.GetType(), JsonSerializerOptionsFactory.WriteIndented);
        }
        
        public string BuildRequestUrl(string clientId,string originPath)
        {

            if (clientId != null
                && clientId.StartsWith("SANDBOX_", StringComparison.Ordinal)
                && !com.alipay.ams.api.SandboxPathResolver.ShouldUseProductionPathInSandbox(originPath))
            {
                originPath = originPath.Replace("/ams/api", "/ams/sandbox/api");
            }

            return originPath;
        }

    }

    
}
