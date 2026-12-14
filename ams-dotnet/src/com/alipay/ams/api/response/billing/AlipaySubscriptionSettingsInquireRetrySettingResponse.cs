using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.billing
{

public class AlipaySubscriptionSettingsInquireRetrySettingResponse : AMSResponse
    {

        public AlipaySubscriptionSettingsInquireRetrySettingResponse() { }

        

        public AlipaySubscriptionSettingsInquireRetrySettingResponse( Result result , SubscriptionRetryConfig settings , string updateTime)
        {
            this.Result = result;
            this.Settings = settings;
            this.UpdateTime = updateTime;
        }

            public Result Result { get; set; }
            public SubscriptionRetryConfig Settings { get; set; }
            public string UpdateTime { get; set; }

        

    }

}
