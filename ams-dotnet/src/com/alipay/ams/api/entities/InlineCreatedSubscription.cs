using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class InlineCreatedSubscription
    {

        public InlineCreatedSubscription() { }

        

        public InlineCreatedSubscription( string subscriptionId , string customerId , string invoiceId , string status , string currentPeriodStart , string currentPeriodEnd , string billingCycleAnchor , string trialStart , string trialEnd , string description , string collectionMethod , string subscriptionNotifyUrl , bool? sendReceipt , List<InlineCreatedSubscriptionItem> subscriptionItems , List<BillingDiscount> discounts)
        {
            this.SubscriptionId = subscriptionId;
            this.CustomerId = customerId;
            this.InvoiceId = invoiceId;
            this.Status = status;
            this.CurrentPeriodStart = currentPeriodStart;
            this.CurrentPeriodEnd = currentPeriodEnd;
            this.BillingCycleAnchor = billingCycleAnchor;
            this.TrialStart = trialStart;
            this.TrialEnd = trialEnd;
            this.Description = description;
            this.CollectionMethod = collectionMethod;
            this.SubscriptionNotifyUrl = subscriptionNotifyUrl;
            this.SendReceipt = sendReceipt;
            this.SubscriptionItems = subscriptionItems;
            this.Discounts = discounts;
        }

            public string SubscriptionId { get; set; }
            public string CustomerId { get; set; }
            public string InvoiceId { get; set; }
            public string Status { get; set; }
            public string CurrentPeriodStart { get; set; }
            public string CurrentPeriodEnd { get; set; }
            public string BillingCycleAnchor { get; set; }
            public string TrialStart { get; set; }
            public string TrialEnd { get; set; }
            public string Description { get; set; }
            public string CollectionMethod { get; set; }
            public string SubscriptionNotifyUrl { get; set; }
            public bool? SendReceipt { get; set; }
            public List<InlineCreatedSubscriptionItem> SubscriptionItems { get; set; }
            public List<BillingDiscount> Discounts { get; set; }

        

    }

}
