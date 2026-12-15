using System;
using System.Collections.Generic;
    
namespace com.alipay.ams.api.entities
{

public class CardPaymentMethodDetail
    {

        public CardPaymentMethodDetail() { }

        

        public CardPaymentMethodDetail( List<string> supportedBrands , string cardToken , string cardNo , CardBrand brand , CardBrand selectedCardBrand , string cardIssuer , string countryIssue , UserName instUserName , string expiryYear , string expiryMonth , Address billingAddress , string mask , string last4 , string paymentMethodDetailMetadata , string maskedCardNo , string fingerprint , string authenticationFlow , string funding , string avsResultRaw , string cvvResultRaw , string bin , string issuerName , string issuingCountry , string lastFour , UserName cardholderName , string cvv , string dateOfBirth , string businessNo , string cardPasswordDigest , string cpf , string payerEmail , string networkTransactionId , bool? is3DSAuthentication , string request3DS , string scaExemptionIndicator , string enableAuthenticationUpgrade , MpiData mpiData , string cardBin)
        {
            this.SupportedBrands = supportedBrands;
            this.CardToken = cardToken;
            this.CardNo = cardNo;
            this.Brand = brand;
            this.SelectedCardBrand = selectedCardBrand;
            this.CardIssuer = cardIssuer;
            this.CountryIssue = countryIssue;
            this.InstUserName = instUserName;
            this.ExpiryYear = expiryYear;
            this.ExpiryMonth = expiryMonth;
            this.BillingAddress = billingAddress;
            this.Mask = mask;
            this.Last4 = last4;
            this.PaymentMethodDetailMetadata = paymentMethodDetailMetadata;
            this.MaskedCardNo = maskedCardNo;
            this.Fingerprint = fingerprint;
            this.AuthenticationFlow = authenticationFlow;
            this.Funding = funding;
            this.AvsResultRaw = avsResultRaw;
            this.CvvResultRaw = cvvResultRaw;
            this.Bin = bin;
            this.IssuerName = issuerName;
            this.IssuingCountry = issuingCountry;
            this.LastFour = lastFour;
            this.CardholderName = cardholderName;
            this.Cvv = cvv;
            this.DateOfBirth = dateOfBirth;
            this.BusinessNo = businessNo;
            this.CardPasswordDigest = cardPasswordDigest;
            this.Cpf = cpf;
            this.PayerEmail = payerEmail;
            this.NetworkTransactionId = networkTransactionId;
            this.Is3DSAuthentication = is3DSAuthentication;
            this.Request3DS = request3DS;
            this.ScaExemptionIndicator = scaExemptionIndicator;
            this.EnableAuthenticationUpgrade = enableAuthenticationUpgrade;
            this.MpiData = mpiData;
            this.CardBin = cardBin;
        }

            public List<string> SupportedBrands { get; set; }
            public string CardToken { get; set; }
            public string CardNo { get; set; }
            public CardBrand Brand { get; set; }
            public CardBrand SelectedCardBrand { get; set; }
            public string CardIssuer { get; set; }
            public string CountryIssue { get; set; }
            public UserName InstUserName { get; set; }
            public string ExpiryYear { get; set; }
            public string ExpiryMonth { get; set; }
            public Address BillingAddress { get; set; }
            public string Mask { get; set; }
            public string Last4 { get; set; }
            public string PaymentMethodDetailMetadata { get; set; }
            public string MaskedCardNo { get; set; }
            /// <summary>
            /// Stable fingerprint for the same card and merchant: 64 lowercase hexadecimal characters. Returned on success when card details are available; otherwise omitted, never null.
            /// </summary>
            [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
            public string Fingerprint { get; set; }
            public string AuthenticationFlow { get; set; }
            /// <summary>
            /// Card funding type: DEBIT, CREDIT, PREPAID, or CHARGE. Unknown funding returns null. Consumers must tolerate null and future strings.
            /// </summary>
            public string Funding { get; set; }
            public string AvsResultRaw { get; set; }
            public string CvvResultRaw { get; set; }
            public string Bin { get; set; }
            public string IssuerName { get; set; }
            public string IssuingCountry { get; set; }
            public string LastFour { get; set; }
            /// <summary>
            /// Cardholder name. First and last names can be null when only a full name is provided.
            /// </summary>
            public UserName CardholderName { get; set; }
            public string Cvv { get; set; }
            public string DateOfBirth { get; set; }
            public string BusinessNo { get; set; }
            public string CardPasswordDigest { get; set; }
            public string Cpf { get; set; }
            public string PayerEmail { get; set; }
            public string NetworkTransactionId { get; set; }
            public bool? Is3DSAuthentication { get; set; }
            public string Request3DS { get; set; }
            public string ScaExemptionIndicator { get; set; }
            public string EnableAuthenticationUpgrade { get; set; }
            public MpiData MpiData { get; set; }
            /// <summary>
            /// Card BIN: the first six or eight digits, up to eight characters.
            /// </summary>
            public string CardBin { get; set; }

        

    }

}
