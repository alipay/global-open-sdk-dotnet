using com.alipay.ams.api.response.billing;
using com.alipay.ams.api.request;
using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.request.billing
{

public class AlipaySubscriptionSettingsUpdateRetrySettingRequest : AMSRequest<AlipaySubscriptionSettingsUpdateRetrySettingResponse>
    {

        public AlipaySubscriptionSettingsUpdateRetrySettingRequest() { }

        

        public AlipaySubscriptionSettingsUpdateRetrySettingRequest( SubscriptionRetryConfig settings)
        {
            this.Settings = settings;
        }

            public SubscriptionRetryConfig Settings { get; set; }

        public override string GetRequestURI(){ return "/ams/api/v1/billing/subscriptionSettings/updateRetrySetting"; } 


    }

}
