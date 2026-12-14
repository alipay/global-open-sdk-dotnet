using com.alipay.ams.api.response.billing;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.billing
{

public class AlipaySubscriptionSettingsInquireRetrySettingRequest : AMSRequest<AlipaySubscriptionSettingsInquireRetrySettingResponse>
    {

        public AlipaySubscriptionSettingsInquireRetrySettingRequest() { }

        

        public override string GetRequestURI(){ return "/ams/api/v1/billing/subscriptionSettings/inquireRetrySetting"; } 


    }

}
