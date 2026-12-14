using com.alipay.ams.api.entities;
using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.response.billing
{

public class AlipaySubscriptionSettingsUpdateRetrySettingResponse : AMSResponse
    {

        public AlipaySubscriptionSettingsUpdateRetrySettingResponse() { }

        

        public AlipaySubscriptionSettingsUpdateRetrySettingResponse( Result result , SubscriptionRetryConfig settings , string updateTime)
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
