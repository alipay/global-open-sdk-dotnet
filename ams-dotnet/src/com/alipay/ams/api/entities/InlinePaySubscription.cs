using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class InlinePaySubscription
    {

        public InlinePaySubscription() { }

        

        public InlinePaySubscription( string customerId , string customerEmail , List<InlineSubscriptionPriceItem> priceItems , InlineSubscriptionTrialSettings trialSettings , string paymentBehavior , string collectionMethod , bool? cancelAtPeriodEnd , string description , List<BillingDiscount> discounts , string subscriptionNotifyUrl , AutomaticTax automaticTax , string taxCalculationId , bool? sendReceipt , InlineSubscriptionCustomerDetails customerDetails)
        {
            this.CustomerId = customerId;
            this.CustomerEmail = customerEmail;
            this.PriceItems = priceItems;
            this.TrialSettings = trialSettings;
            this.PaymentBehavior = paymentBehavior;
            this.CollectionMethod = collectionMethod;
            this.CancelAtPeriodEnd = cancelAtPeriodEnd;
            this.Description = description;
            this.Discounts = discounts;
            this.SubscriptionNotifyUrl = subscriptionNotifyUrl;
            this.AutomaticTax = automaticTax;
            this.TaxCalculationId = taxCalculationId;
            this.SendReceipt = sendReceipt;
            this.CustomerDetails = customerDetails;
        }

            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string CustomerId { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string CustomerEmail { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public List<InlineSubscriptionPriceItem> PriceItems { get; set; }
            public InlineSubscriptionTrialSettings TrialSettings { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string PaymentBehavior { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string CollectionMethod { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public bool? CancelAtPeriodEnd { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string Description { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public List<BillingDiscount> Discounts { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string SubscriptionNotifyUrl { get; set; }
            public AutomaticTax AutomaticTax { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string TaxCalculationId { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public bool? SendReceipt { get; set; }
            public InlineSubscriptionCustomerDetails CustomerDetails { get; set; }

        

    }

}
