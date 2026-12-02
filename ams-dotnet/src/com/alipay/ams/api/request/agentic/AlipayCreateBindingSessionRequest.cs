using com.alipay.ams.api.response.agentic;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.agentic
{

public class AlipayCreateBindingSessionRequest : AMSRequest<AlipayCreateBindingSessionResponse>
    {

        public AlipayCreateBindingSessionRequest() { }

        

        public AlipayCreateBindingSessionRequest( string bindingRequestId , string userLoginId , AgenticSessionAgentInfo agent , bool? authorizeOnBind , AgenticBindingPaymentMethod paymentMethod , string purchaseType , AgenticMandate mandate , string redirectUrl , AgenticSessionEnv env , string userRegion , string bindingNotificationUrl)
        {
            this.BindingRequestId = bindingRequestId;
            this.UserLoginId = userLoginId;
            this.Agent = agent;
            this.AuthorizeOnBind = authorizeOnBind;
            this.PaymentMethod = paymentMethod;
            this.PurchaseType = purchaseType;
            this.Mandate = mandate;
            this.RedirectUrl = redirectUrl;
            this.Env = env;
            this.UserRegion = userRegion;
            this.BindingNotificationUrl = bindingNotificationUrl;
        }

            public string BindingRequestId { get; set; }
            public string UserLoginId { get; set; }
            public AgenticSessionAgentInfo Agent { get; set; }
            public bool? AuthorizeOnBind { get; set; }
            public AgenticBindingPaymentMethod PaymentMethod { get; set; }
            public string PurchaseType { get; set; }
            public AgenticMandate Mandate { get; set; }
            public string RedirectUrl { get; set; }
            public AgenticSessionEnv Env { get; set; }
            public string UserRegion { get; set; }
            public string BindingNotificationUrl { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/agenticPayment/createBindingSession"; } 


    }

}
