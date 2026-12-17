using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class Buyer
    {

        public Buyer() { }

        

        // Preserve the existing sixteen-field positional constructor.
        public Buyer( List<string> preferredLocales , string businessName , string buyerType , string referenceBuyerId , UserName buyerName , string buyerPhoneNo , string buyerEmail , string buyerRegistrationTime , bool? isAccountVerified , int? successfulOrderCount , string buyerPhoneNoContryCode , Amount successfulOrderAmount , string dateOfLastPaidPurchase , string dateOfFirstPaidPurchase , List<BuyerTaxId> taxIds , Address businessAddress) : this(preferredLocales, businessName, buyerType, referenceBuyerId, buyerName, buyerPhoneNo, buyerEmail, buyerRegistrationTime, isAccountVerified, successfulOrderCount, buyerPhoneNoContryCode, successfulOrderAmount, dateOfLastPaidPurchase, dateOfFirstPaidPurchase, taxIds, businessAddress, null)
        {
        }

        public Buyer( List<string> preferredLocales , string businessName , string buyerType , string referenceBuyerId , UserName buyerName , string buyerPhoneNo , string buyerEmail , string buyerRegistrationTime , bool? isAccountVerified , int? successfulOrderCount , string buyerPhoneNoContryCode , Amount successfulOrderAmount , string dateOfLastPaidPurchase , string dateOfFirstPaidPurchase , List<BuyerTaxId> taxIds , Address businessAddress , string billingCustomerId)
        {
            this.PreferredLocales = preferredLocales;
            this.BusinessName = businessName;
            this.BuyerType = buyerType;
            this.ReferenceBuyerId = referenceBuyerId;
            this.BuyerName = buyerName;
            this.BuyerPhoneNo = buyerPhoneNo;
            this.BuyerEmail = buyerEmail;
            this.BuyerRegistrationTime = buyerRegistrationTime;
            this.IsAccountVerified = isAccountVerified;
            this.SuccessfulOrderCount = successfulOrderCount;
            this.BuyerPhoneNoContryCode = buyerPhoneNoContryCode;
            this.SuccessfulOrderAmount = successfulOrderAmount;
            this.DateOfLastPaidPurchase = dateOfLastPaidPurchase;
            this.DateOfFirstPaidPurchase = dateOfFirstPaidPurchase;
            this.TaxIds = taxIds;
            this.BusinessAddress = businessAddress;
            this.BillingCustomerId = billingCustomerId;
        }

            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public List<string> PreferredLocales { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string BusinessName { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string BuyerType { get; set; }
            public string ReferenceBuyerId { get; set; }
            public UserName BuyerName { get; set; }
            public string BuyerPhoneNo { get; set; }
            public string BuyerEmail { get; set; }
            public string BuyerRegistrationTime { get; set; }
            public bool? IsAccountVerified { get; set; }
            public int? SuccessfulOrderCount { get; set; }
            public string BuyerPhoneNoContryCode { get; set; }
            public Amount SuccessfulOrderAmount { get; set; }
            public string DateOfLastPaidPurchase { get; set; }
            public string DateOfFirstPaidPurchase { get; set; }
            public List<BuyerTaxId> TaxIds { get; set; }
            public Address BusinessAddress { get; set; }
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string BillingCustomerId { get; set; }

        

    }

}
