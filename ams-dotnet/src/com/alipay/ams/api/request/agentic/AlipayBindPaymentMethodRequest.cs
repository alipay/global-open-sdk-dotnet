using com.alipay.ams.api.response.agentic;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.agentic
{

public class AlipayBindPaymentMethodRequest : AMSRequest<AlipayBindPaymentMethodResponse>
    {

        public AlipayBindPaymentMethodRequest() { }

        

        public AlipayBindPaymentMethodRequest( string bindingRequestId , string userLoginId , AgenticAgentInfo agent , string userRegion , Env env , string redirectUrl , string bindingNotificationUrl , AgenticBindPaymentMethod paymentMethod)
        {
            this.BindingRequestId = bindingRequestId;
            this.UserLoginId = userLoginId;
            this.Agent = agent;
            this.UserRegion = userRegion;
            this.Env = env;
            this.RedirectUrl = redirectUrl;
            this.BindingNotificationUrl = bindingNotificationUrl;
            this.PaymentMethod = paymentMethod;
        }

            public string BindingRequestId { get; set; }
            public string UserLoginId { get; set; }
            public AgenticAgentInfo Agent { get; set; }
            public string UserRegion { get; set; }
            public Env Env { get; set; }
            public string RedirectUrl { get; set; }
            public string BindingNotificationUrl { get; set; }
            public AgenticBindPaymentMethod PaymentMethod { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/agenticPayment/bindPaymentMethod"; } 


    }

}
